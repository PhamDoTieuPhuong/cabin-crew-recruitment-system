using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using CcrpmBackend.Models; // Đảm bảo đã có Model Notification
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public NotificationController(CcrpmDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách thông báo của tôi
        [HttpGet]
        public async Task<IActionResult> GetMyNotifications()
        {
            // SỬA LỖI CS8602: Kiểm tra null an toàn
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim.Value);

            var notifs = await _context.Notifications
                .Where(n => n.UserID == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
            return Ok(notifs);
        }

        // Lấy số lượng chưa đọc
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            // SỬA LỖI CS8602: Kiểm tra null an toàn
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim.Value);

            var count = await _context.Notifications.CountAsync(n => n.UserID == userId && !n.IsRead);
            return Ok(new { Count = count });
        }

        // Đánh dấu đã đọc
        [HttpPut("read/{id}")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var notif = await _context.Notifications.FindAsync(id);
            if (notif == null) return NotFound();
            
            // (Optional) Kiểm tra quyền sở hữu thông báo nếu cần thiết
            
            notif.IsRead = true;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}