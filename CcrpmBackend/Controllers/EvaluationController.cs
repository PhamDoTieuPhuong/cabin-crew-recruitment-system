using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using CcrpmBackend.DTOs.Evaluation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EvaluationController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public EvaluationController(CcrpmDbContext context)
        {
            _context = context;
        }

        // --- 1. LẤY TIÊU CHÍ ĐÁNH GIÁ (Cho form chấm điểm) ---
        [Authorize(Roles = "Recruiter,Administrator")]
        [HttpGet("criteria")]
        public async Task<IActionResult> GetCriteria([FromQuery] string type)
        {
            var criteria = await _context.EvaluationCriteria
                .Where(c => c.Type == type)
                .Select(c => new 
                {
                    c.CriteriaID,
                    c.Name,
                    c.MaxScore,
                    c.Description
                })
                .ToListAsync();

            return Ok(criteria);
        }

        // --- 2. NỘP ĐÁNH GIÁ (Submit Score) ---
        [Authorize(Roles = "Recruiter")]
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitEvaluation([FromBody] SubmitEvaluationDto dto)
        {
            var recruiterIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(recruiterIdStr)) return Unauthorized();
            int recruiterId = int.Parse(recruiterIdStr);

            var application = await _context.Applications.FindAsync(dto.ApplicationId);
            if (application == null) return NotFound(new { Message = "Không tìm thấy hồ sơ ứng viên." });

            // Lưu điểm chi tiết
            foreach (var scoreItem in dto.Scores)
            {
                var score = new EvaluationScore
                {
                    ApplicationID = dto.ApplicationId,
                    CriteriaID = scoreItem.CriteriaId,
                    RecruiterID = recruiterId, // Sửa ExaminerUserID -> RecruiterID
                    Score = scoreItem.Score,
                    Comment = scoreItem.Comment,
                    CreatedAt = DateTime.UtcNow // Sửa EvaluationDate -> CreatedAt
                };
                _context.EvaluationScores.Add(score);
            }

            // Cập nhật trạng thái hồ sơ dựa trên kết quả
            if (dto.FinalStatus.ToLower() == "pass")
            {
                application.Status = "Passed"; // Thay ApplicationStatus bằng string
                // Logic chuyển vòng có thể thêm ở đây (ví dụ: CurrentStage = "Interview")
            }
            else if (dto.FinalStatus.ToLower() == "fail")
            {
                application.Status = "Rejected"; // Thay ApplicationStatus bằng string
            }

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã lưu kết quả đánh giá." });
        }

        // --- 3. LẤY KẾT QUẢ ĐÁNH GIÁ CỦA 1 HỒ SƠ ---
        [Authorize]
        [HttpGet("application/{appId}")]
        public async Task<IActionResult> GetEvaluationResult(int appId)
        {
            var scores = await _context.EvaluationScores
                .Include(s => s.Criteria)
                .Include(s => s.Recruiter)
                .Where(s => s.ApplicationID == appId)
                .ToListAsync();

            if (!scores.Any()) return NotFound(new { Message = "Chưa có dữ liệu đánh giá cho hồ sơ này." });

            var result = new
            {
                ApplicationId = appId,
                RecruiterName = scores.FirstOrDefault()?.Recruiter.FullName ?? "Unknown",
                EvaluationDate = scores.FirstOrDefault()?.CreatedAt,
                TotalScore = scores.Sum(s => s.Score),
                Details = scores.Select(s => new 
                {
                    CriteriaName = s.Criteria.Name,
                    MaxScore = s.Criteria.MaxScore,
                    Score = s.Score,
                    Comment = s.Comment
                })
            };

            return Ok(result);
        }
        // --- 4. TẠO TIÊU CHÍ MỚI (Admin) ---
        [Authorize(Roles = "Administrator")]
        [HttpPost("criteria/create")]
        public async Task<IActionResult> CreateCriteria([FromBody] CreateCriteriaDto dto)
        {
            var criteria = new EvaluationCriteria
            {
                Name = dto.Name,
                Description = dto.Description,
                MaxScore = dto.MaxScore,
                Type = dto.Type // "Interview", "Exam"
            };

            _context.EvaluationCriteria.Add(criteria);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Tạo tiêu chí thành công!", Id = criteria.CriteriaID });
        }

        // --- 5. XÓA TIÊU CHÍ (Admin) ---
        [Authorize(Roles = "Administrator")]
        [HttpDelete("criteria/{id}")]
        public async Task<IActionResult> DeleteCriteria(int id)
        {
            var criteria = await _context.EvaluationCriteria.FindAsync(id);
            if (criteria == null) return NotFound(new { Message = "Không tìm thấy tiêu chí." });

            // Kiểm tra xem tiêu chí đã được sử dụng để chấm điểm chưa (Ràng buộc dữ liệu)
            bool isUsed = await _context.EvaluationScores.AnyAsync(s => s.CriteriaID == id);
            if (isUsed) return BadRequest(new { Message = "Không thể xóa tiêu chí đã có dữ liệu chấm điểm." });

            _context.EvaluationCriteria.Remove(criteria);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa tiêu chí." });
        }
    }
}