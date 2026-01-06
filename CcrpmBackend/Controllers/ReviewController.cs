using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using CcrpmBackend.DTOs.Application; 
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public ReviewController(CcrpmDbContext context)
        {
            _context = context;
        }

        // --- 1. LẤY DANH SÁCH HỒ SƠ CẦN DUYỆT (Cho Recruiter) ---
        [Authorize(Roles = "Recruiter,Administrator")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingApplications([FromQuery] string? campaignId)
        {
            var query = _context.Applications
                .Include(a => a.Candidate)
                .Include(a => a.Campaign)
                .Where(a => a.Status == "Pending" || a.Status == "Reviewing");

            if (!string.IsNullOrEmpty(campaignId) && int.TryParse(campaignId, out int cId))
            {
                query = query.Where(a => a.CampaignID == cId);
            }

            var apps = await query
                .OrderByDescending(a => a.AppliedAt)
                .Select(a => new ReviewApplicationDto
                {
                    ApplicationID = a.ApplicationID,
                    CandidateName = a.Candidate.FullName,
                    CampaignName = a.Campaign.Name, // Sửa CampaignName -> Name
                    AppliedAt = a.AppliedAt,
                    CurrentStage = a.CurrentStage,
                    Status = a.Status
                })
                .ToListAsync();

            return Ok(apps);
        }

        // --- 2. DUYỆT / LOẠI HỒ SƠ (Chuyển vòng) ---
        [Authorize(Roles = "Recruiter,Administrator")]
        [HttpPost("{id}/decision")]
        public async Task<IActionResult> MakeDecision(int id, [FromBody] string decision) // decision: "Approve" or "Reject"
        {
            var app = await _context.Applications.FindAsync(id);
            if (app == null) return NotFound();

            if (decision == "Approve")
            {
                // Logic chuyển vòng tiếp theo
                if (app.CurrentStage == "Review") app.CurrentStage = "Exam";
                else if (app.CurrentStage == "Exam") app.CurrentStage = "Interview";
                else if (app.CurrentStage == "Interview") app.Status = "Passed"; // Final
                
                app.Status = "Approved"; // Hoặc trạng thái trung gian
            }
            else
            {
                app.Status = "Rejected";
            }

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Đã cập nhật trạng thái hồ sơ." });
        }
    }
}