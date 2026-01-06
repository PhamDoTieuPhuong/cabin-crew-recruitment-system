using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using CcrpmBackend.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator")]
    public class UserController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public UserController(CcrpmDbContext context)
        {
            _context = context;
        }

        // --- HÀM MỚI: Lấy danh sách User ---
        [HttpGet] // URL: api/User
        public async Task<IActionResult> GetAllUsers([FromQuery] string? role, [FromQuery] string? search)
        {
            var query = _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .AsQueryable();

            if (!string.IsNullOrEmpty(role) && role != "All")
            {
                query = query.Where(u => u.UserRoles.Any(ur => ur.Role.RoleName == role));
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.FullName.Contains(search) || u.Email.Contains(search));
            }

            var users = await query
                .Select(u => new
                {
                    u.UserID,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber,
                    // SỬA LỖI CS8602: Cách viết an toàn hơn
                    Role = u.UserRoles.Select(ur => ur.Role.RoleName).FirstOrDefault() ?? "No Role",
                    u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return Ok(users);
        }

        // --- Xóa User ---
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { Message = "Không tìm thấy người dùng." });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Đã xóa người dùng thành công." });
        }

        // --- Khóa/Mở khóa User ---
        [HttpPatch("{id}/toggle-status")]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { Message = "Không tìm thấy người dùng." });

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Cập nhật trạng thái thành công.", IsActive = user.IsActive });
        }
    }
}