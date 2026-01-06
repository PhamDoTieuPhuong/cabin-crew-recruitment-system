using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.DTOs;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CcrpmBackend.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CcrpmBackend.Controllers
{
    // DTOs cho chức năng quên mật khẩu
    public class ForgotPasswordDto
    {
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordDto
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly CcrpmDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly INotificationService _notificationService; // Thêm Service thông báo

        public AuthController(
            CcrpmDbContext context,
            IPasswordHasher<User> passwordHasher,
            ITokenService tokenService,
            INotificationService notificationService) // Inject vào Constructor
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _notificationService = notificationService;
        }

        // --- 1. ĐĂNG KÝ (QUAN TRỌNG: Cần thêm hàm này) ---
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            // Kiểm tra Email tồn tại
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { Message = "Email này đã được sử dụng." });
            }

            // Tạo User mới
            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber, // <--- BỔ SUNG DÒNG NÀY
                CreatedAt = DateTime.UtcNow,
            };

            // Băm mật khẩu
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Gán quyền "Candidate"
            var candidateRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Candidate");
            if (candidateRole != null)
            {
                _context.UserRoles.Add(new UserRole { UserID = user.UserID, RoleID = candidateRole.RoleID });
                await _context.SaveChangesAsync();
            }

            return Ok(new { Message = "Đăng ký thành công! Vui lòng đăng nhập." });
        }

        // --- 2. TẠO TÀI KHOẢN NỘI BỘ ---
        [Authorize(Roles = "Administrator")]
        [HttpPost("create-internal")]
        public async Task<IActionResult> CreateInternalUser([FromBody] RegisterDto registerDto)
        {
            var roleToAssign = string.IsNullOrEmpty(registerDto.Role) ? "Candidate" : registerDto.Role;
            return await CreateNewUser(registerDto, roleToAssign);
        }

        // --- PRIVATE HELPER ---
        private async Task<IActionResult> CreateNewUser(RegisterDto dto, string roleName)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return BadRequest(new { Message = "Email này đã được sử dụng." });
            }

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == roleName);
            if (role == null) return BadRequest(new { Message = $"Lỗi: Vai trò '{roleName}' không tồn tại." });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var newUser = new User
                {
                    Email = dto.Email,
                    FullName = dto.FullName,
                    PhoneNumber = dto.PhoneNumber,
                    CreatedAt = DateTime.UtcNow
                };

                newUser.PasswordHash = _passwordHasher.HashPassword(newUser, dto.Password);

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                _context.UserRoles.Add(new UserRole { UserID = newUser.UserID, RoleID = role.RoleID });
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return Ok(new { Message = $"Tạo tài khoản thành công với vai trò {roleName}!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "Lỗi khi tạo tài khoản.", Detail = ex.Message });
            }
        }

        // --- 3. ĐĂNG NHẬP ---
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null) return Unauthorized(new { Message = "Email hoặc mật khẩu không đúng." });

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
            if (result == PasswordVerificationResult.Failed) return Unauthorized(new { Message = "Email hoặc mật khẩu không đúng." });

            var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();
            var token = _tokenService.CreateToken(user, roles);

            return Ok(new
            {
                Message = "Đăng nhập thành công!",
                Token = token,
                FullName = user.FullName,
                Roles = roles,
                UserId = user.UserID
            });
        }

        // --- 4. LẤY THÔNG TIN USER ---
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            if (!int.TryParse(userIdClaim.Value, out int userId)) return Unauthorized();

            var user = await _context.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null) return NotFound();

            var roles = user.UserRoles.Select(ur => ur.Role.RoleName).ToList();

            return Ok(new
            {
                user.UserID,
                user.Email,
                user.FullName,
                user.PhoneNumber,
                Roles = roles
            });
        }

        // --- 5. QUÊN MẬT KHẨU (MỚI) ---
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return BadRequest(new { Message = "Email không tồn tại trong hệ thống." });

            var resetToken = Guid.NewGuid().ToString().Substring(0, 6).ToUpper(); // Mã giả lập 6 ký tự

            // Gửi email qua Service
            var subject = "Yêu cầu đặt lại mật khẩu - CCRPMS";
            var body = $"Mã xác nhận của bạn là: {resetToken}. Mã có hiệu lực trong 15 phút.";

            await _notificationService.SendGeneralNotificationAsync(user.Email, subject, body);

            // Log ra console để bạn test (vì chưa gửi mail thật)
            Console.WriteLine($"[RESET PASSWORD] Token cho {dto.Email}: {resetToken}");

            return Ok(new { Message = "Mã xác nhận đã được gửi đến email của bạn.", TestToken = resetToken });
        }

        // --- 6. ĐẶT LẠI MẬT KHẨU (MỚI) ---
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return BadRequest(new { Message = "User không tồn tại." });

            // Kiểm tra Token (Logic giả lập - bỏ qua bước check token thật)

            // Hash mật khẩu mới
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đặt lại mật khẩu thành công! Vui lòng đăng nhập lại." });
        }
    }
}