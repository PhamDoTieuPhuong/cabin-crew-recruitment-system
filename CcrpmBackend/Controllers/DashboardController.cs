using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CcrpmBackend.Data;
using CcrpmBackend.Models;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // SỬA: Cho phép cả Admin và Recruiter truy cập
    [Authorize(Roles = "Administrator,Recruiter")] 
    public class DashboardController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public DashboardController(CcrpmDbContext context)
        {
            _context = context;
        }

        // 1. LẤY SỐ LIỆU TỔNG QUAN
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var totalCandidates = await _context.UserRoles.Include(ur => ur.Role).CountAsync(ur => ur.Role.RoleName == "Candidate");
            var activeCampaigns = await _context.Campaigns.CountAsync(c => c.IsActive);
            var pendingApplications = await _context.Applications.CountAsync(a => a.Status == "Pending");
            var upcomingSchedules = await _context.Schedules.CountAsync(s => s.StartTime > DateTime.UtcNow);

            return Ok(new
            {
                TotalCandidates = totalCandidates,
                ActiveCampaigns = activeCampaigns,
                PendingApplications = pendingApplications,
                UpcomingSchedules = upcomingSchedules
            });
        }

        // 2. LẤY DỮ LIỆU BIỂU ĐỒ
        [HttpGet("chart-data")]
        public async Task<IActionResult> GetChartData()
        {
            var campaignStats = await _context.Campaigns
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .Select(c => new { Name = c.Name, AppCount = _context.Applications.Count(a => a.CampaignID == c.CampaignID) })
                .ToListAsync();

            var statusStats = await _context.Applications
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            return Ok(new { Campaigns = campaignStats, StatusDistribution = statusStats });
        }
    }
}