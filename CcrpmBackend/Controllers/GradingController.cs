using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using CcrpmBackend.DTOs.Grading;
using System.Security.Claims;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradingController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public GradingController(CcrpmDbContext context)
        {
            _context = context;
        }

        // 1. RECRUITER: Lấy danh sách bài cần chấm
        [HttpGet("examiner/pending")]
        public async Task<IActionResult> GetPendingForExaminer()
        {
            var list = await _context.TestAttempts
                .Include(t => t.Candidate) // Sửa: User -> Candidate
                .Include(t => t.PromotionTest)
                .Where(t => t.GradingStatus == GradingStatus.PendingGrading || t.GradingStatus == GradingStatus.Rejected)
                .Select(t => new GradingListItemDto {
                    Id = t.AttemptID, // Sửa: Id -> AttemptID
                    CandidateName = t.Candidate.FullName, // Sửa: User -> Candidate
                    TestTitle = t.PromotionTest.TestName, // Sửa: Title -> TestName
                    SubmittedAt = t.StartTime,
                    Status = t.GradingStatus.ToString()
                })
                .ToListAsync();
            return Ok(list);
        }

        // 2. RECRUITER: Nộp kết quả chấm
        [HttpPost("examiner/submit")]
        public async Task<IActionResult> SubmitGrade([FromBody] SubmitGradeDto dto)
        {
            var attempt = await _context.TestAttempts.FindAsync(dto.AttemptId);
            if (attempt == null) return NotFound("Không tìm thấy bài thi");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; 

            attempt.ExaminerScore = dto.Score;
            attempt.ExaminerFeedback = dto.Feedback;
            attempt.ExaminerId = userId;
            attempt.GradingStatus = GradingStatus.PendingApproval; 

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã gửi kết quả chấm lên Admin." });
        }

        // 3. ADMIN: Lấy danh sách cần duyệt
        [HttpGet("admin/pending-approval")]
        public async Task<IActionResult> GetPendingApproval()
        {
            var list = await _context.TestAttempts
                .Include(t => t.Candidate) // Sửa: User -> Candidate
                .Include(t => t.PromotionTest)
                .Where(t => t.GradingStatus == GradingStatus.PendingApproval)
                .Select(t => new GradingListItemDto {
                    Id = t.AttemptID, // Sửa: Id -> AttemptID
                    CandidateName = t.Candidate.FullName, // Sửa: User -> Candidate
                    TestTitle = t.PromotionTest.TestName, 
                    Status = t.GradingStatus.ToString(),
                    ExaminerScore = t.ExaminerScore,
                    ExaminerName = "Giám khảo" 
                })
                .ToListAsync();
            return Ok(list);
        }

        // 4. ADMIN: Duyệt hoặc Từ chối
        [HttpPost("admin/review")]
        public async Task<IActionResult> ReviewGrade([FromBody] ReviewGradeDto dto)
        {
            var attempt = await _context.TestAttempts.FindAsync(dto.AttemptId);
            if (attempt == null) return NotFound();

            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (dto.Action == "APPROVE")
            {
                attempt.GradingStatus = GradingStatus.Completed;
                attempt.Score = attempt.ExaminerScore ?? 0; 
                attempt.AdminReviewerId = adminId;
            }
            else // REJECT
            {
                attempt.GradingStatus = GradingStatus.Rejected; 
                attempt.AdminReviewNote = dto.Reason;
                attempt.AdminReviewerId = adminId;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã cập nhật trạng thái." });
        }
    }
}