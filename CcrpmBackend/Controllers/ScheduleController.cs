using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using CcrpmBackend.DTOs.Schedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public ScheduleController(CcrpmDbContext context)
        {
            _context = context;
        }

        // --- 1. LẤY DANH SÁCH LỊCH HẸN (Admin/Recruiter) ---
        // Đã cập nhật để nhận tham số lọc từ Frontend
        [Authorize(Roles = "Administrator,Recruiter")]
        [HttpGet]
        public async Task<IActionResult> GetAllSchedules(
            [FromQuery] DateTime? date,
            [FromQuery] string? type,
            [FromQuery] string? status,
            [FromQuery] string? search)
        {
            var query = _context.Schedules
                .Include(s => s.Application).ThenInclude(a => a.Candidate)
                .Include(s => s.Application).ThenInclude(a => a.Campaign)
                .AsQueryable();

            // Lọc theo ngày
            if (date.HasValue)
            {
                query = query.Where(s => s.StartTime.Date == date.Value.Date);
            }

            // Lọc theo loại (Interview, MedicalExam)
            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(s => s.Type == type);
            }

            // Lọc theo trạng thái (Scheduled, Completed, Cancelled)
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(s => s.Status == status);
            }

            // Tìm kiếm theo tên Ứng viên hoặc tên Chiến dịch
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.Application.Candidate.FullName.Contains(search) ||
                                         s.Application.Campaign.Name.Contains(search));
            }

            var schedules = await query
                .OrderByDescending(s => s.StartTime) // Mới nhất lên đầu
                .Select(s => new ScheduleDto
                {
                    ScheduleID = s.ScheduleID,
                    ApplicationID = s.ApplicationID,
                    CandidateName = s.Application.Candidate.FullName,
                    CampaignName = s.Application.Campaign.Name,
                    Title = s.Title,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Location = s.Location,
                    Type = s.Type,
                    Status = s.Status
                })
                .ToListAsync();

            return Ok(schedules);
        }

        // --- 2. LẤY LỊCH HẸN CỦA TÔI (Candidate) ---
        [Authorize(Roles = "Candidate")]
        [HttpGet("my-schedule")]
        public async Task<IActionResult> GetMySchedules()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            int userId = int.Parse(userIdStr);

            var schedules = await _context.Schedules
                .Include(s => s.Application)
                .Where(s => s.Application.CandidateID == userId)
                .OrderByDescending(s => s.StartTime)
                .Select(s => new ScheduleDto
                {
                    ScheduleID = s.ScheduleID,
                    ApplicationID = s.ApplicationID,
                    CandidateName = "Me",
                    CampaignName = "N/A",
                    Title = s.Title,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Location = s.Location,
                    Type = s.Type,
                    Status = s.Status
                })
                .ToListAsync();

            return Ok(schedules);
        }

        // --- 3. TẠO LỊCH HẸN MỚI (Admin) ---
        [Authorize(Roles = "Administrator")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateSchedule([FromBody] CreateScheduleDto dto)
        {
            var creatorIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(creatorIdStr)) return Unauthorized();
            int creatorId = int.Parse(creatorIdStr);

            if (dto.StartTime >= dto.EndTime)
                return BadRequest(new { Message = "Thời gian kết thúc phải sau thời gian bắt đầu." });

            // --- BỔ SUNG: Kiểm tra Application ID có tồn tại không ---
            var applicationExists = await _context.Applications.AnyAsync(a => a.ApplicationID == dto.ApplicationId);
            if (!applicationExists)
            {
                return BadRequest(new { Message = "Mã hồ sơ (Application ID) không tồn tại." });
            }
            // ---------------------------------------------------------

            bool isConflict = await _context.Schedules.AnyAsync(s =>
                s.ApplicationID == dto.ApplicationId &&
                ((dto.StartTime >= s.StartTime && dto.StartTime < s.EndTime) ||
                 (dto.EndTime > s.StartTime && dto.EndTime <= s.EndTime))
            );

            if (isConflict)
                return BadRequest(new { Message = "Ứng viên đã có lịch hẹn khác trong khung giờ này." });

            var schedule = new Schedule
            {
                ApplicationID = dto.ApplicationId,
                Title = dto.Title,
                Description = dto.Description,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Location = dto.Location,
                Type = dto.Type,
                Status = "Scheduled",
                CreatorUserID = creatorId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Schedules.Add(schedule);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Tạo lịch hẹn thành công!", ScheduleId = schedule.ScheduleID });
        }

        // --- 4. XÓA LỊCH HẸN (Admin) ---
        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSchedule(int id)
        {
            var schedule = await _context.Schedules.FindAsync(id);
            if (schedule == null) return NotFound(new { Message = "Không tìm thấy lịch hẹn." });

            _context.Schedules.Remove(schedule);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã hủy lịch hẹn thành công." });
        }
    }
}