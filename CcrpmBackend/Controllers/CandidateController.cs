using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using CcrpmBackend.DTOs.Candidate;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CcrpmBackend.Services;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Candidate")]
    public class CandidateController : ControllerBase
    {
        private readonly CcrpmDbContext _context;
        private readonly IFileStorageService _fileStorage;

        public CandidateController(CcrpmDbContext context, IFileStorageService fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        // 1. LẤY THÔNG TIN PROFILE
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim.Value);

            // Lấy trực tiếp từ bảng User
            var user = await _context.Users.FindAsync(userId);

            if (user == null) return NotFound();

            string baseUrl = $"{Request.Scheme}://{Request.Host}";

            // Map dữ liệu từ Entity User sang DTO để trả về Frontend
            return Ok(new CandidateProfileDto
            {
                UserID = user.UserID,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber, // Đã có trong User
                Address = user.Address,         // Đã có trong User
                DateOfBirth = user.DateOfBirth, // Đã có trong User
                IdentificationNumber = user.IdentificationNumber, // Đã có trong User
                Height = user.Height,           // Đã có trong User
                Weight = user.Weight,           // Đã có trong User
                AvatarUrl = !string.IsNullOrEmpty(user.AvatarUrl) ? user.AvatarUrl : "https://via.placeholder.com/100" // Ảnh mặc định nếu null
            });
        }

        // 2. CẬP NHẬT THÔNG TIN
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim.Value);

            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            // Cập nhật dữ liệu từ Frontend vào Database
            user.PhoneNumber = dto.PhoneNumber;
            user.Address = dto.Address;
            user.IdentificationNumber = dto.IdentificationNumber;
            user.Height = dto.Height;
            user.Weight = dto.Weight;

            // Xử lý ngày sinh (chuyển string sang DateTime nếu DTO gửi string, hoặc gán thẳng nếu DTO là DateTime)
            // Giả sử DTO.DateOfBirth là DateTime? hoặc string chuẩn ISO
            user.DateOfBirth = dto.DateOfBirth;

            await _context.SaveChangesAsync(); // LƯU VÀO DB

            return Ok(new { Message = "Cập nhật hồ sơ thành công!" });
        }

        // 3. UPLOAD AVATAR
        [HttpPost("avatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Vui lòng chọn file ảnh.");

            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

                // --- BỔ SUNG DÒNG NÀY ĐỂ SỬA LỖI CS8602 ---
                if (userIdClaim == null) return Unauthorized();
                // ------------------------------------------

                int userId = int.Parse(userIdClaim.Value);
                var user = await _context.Users.FindAsync(userId);
                if (user == null) return NotFound();

                // Lưu file
                var path = await _fileStorage.SaveFileAsync(file, "avatars");

                // Cập nhật đường dẫn vào User
                user.AvatarUrl = path;
                await _context.SaveChangesAsync();

                return Ok(new { Message = "Đổi ảnh đại diện thành công!", Url = path });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi upload: " + ex.Message);
            }
        }
    }
}