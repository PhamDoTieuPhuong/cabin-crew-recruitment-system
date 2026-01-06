using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using CcrpmBackend.DTOs.Application;
using CcrpmBackend.DTOs.Campaign;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using CcrpmBackend.Services;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        private readonly CcrpmDbContext _context;
        private readonly IFileStorageService _fileStorage;
        private readonly IAuditService _auditService;
        private readonly INotificationService _emailService;

        public ApplicationController(
            CcrpmDbContext context,
            IFileStorageService fileStorage,
            IAuditService auditService,
            INotificationService emailService)
        {
            _context = context;
            _fileStorage = fileStorage;
            _auditService = auditService;
            _emailService = emailService;
        }

        // ============================================================
        //  👇 HÀM MỚI QUAN TRỌNG: Lấy danh sách hồ sơ (Sửa lỗi 404)
        // ============================================================
        [Authorize(Roles = "Administrator,Recruiter")]
        [HttpGet] // Map vào GET: api/Application
        public async Task<IActionResult> GetAllApplications(
            [FromQuery] string? search,
            [FromQuery] int? campaignId,
            [FromQuery] string? round)
        {
            var query = _context.Applications
                .Include(a => a.Candidate)
                .Include(a => a.Campaign)
                .AsQueryable();

            // 1. Lọc theo từ khóa (Tên hoặc Email)
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a => a.Candidate.FullName.Contains(search) ||
                                         a.Candidate.Email.Contains(search));
            }

            // 2. Lọc theo Chiến dịch
            if (campaignId.HasValue)
            {
                query = query.Where(a => a.CampaignID == campaignId.Value);
            }

            // 3. Lọc theo Vòng (CurrentStage)
            if (!string.IsNullOrEmpty(round))
            {
                query = query.Where(a => a.CurrentStage == round);
            }

            // 4. Sắp xếp mới nhất lên đầu và chọn lọc dữ liệu trả về
            var applications = await query
                .OrderByDescending(a => a.AppliedAt)
                .Select(a => new
                {
                    ApplicationID = a.ApplicationID,
                    Candidate = new
                    {
                        FullName = a.Candidate.FullName,
                        Email = a.Candidate.Email
                    },
                    Campaign = new { Name = a.Campaign.Name },
                    CurrentRound = a.CurrentStage, // Để khớp với JS: app.currentRound
                    Status = a.Status,
                    AppliedDate = a.AppliedAt // Để khớp với JS: app.appliedDate (nếu JS dùng) hoặc app.AppliedAt
                })
                .ToListAsync();

            return Ok(applications);
        }
        // ============================================================

        // --- 1. LẤY DANH SÁCH CHIẾN DỊCH (Dropdown) ---
        [HttpGet("campaigns-dropdown")]
        public async Task<IActionResult> GetCampaignsDropdown([FromQuery] string? type)
        {
            var query = _context.Campaigns.Where(c => c.IsActive && c.EndDate >= DateTime.UtcNow);
            if (!string.IsNullOrEmpty(type)) query = query.Where(c => c.Type == type);

            var campaigns = await query.Select(c => new CampaignDto
            {
                CampaignID = c.CampaignID,
                Name = c.Name,
                Type = c.Type,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Description = c.Description,
                CreatedAt = c.CreatedAt,
                TargetQuantity = c.TargetQuantity
            }).ToListAsync();

            return Ok(campaigns);
        }

        // --- 2. NỘP HỒ SƠ ---
        [Authorize(Roles = "Candidate")]
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitApplication([FromForm] SubmitApplicationDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            int userId = int.Parse(userIdStr);

            if (await _context.Applications.AnyAsync(a => a.CandidateID == userId && a.CampaignID == dto.CampaignId))
            {
                return BadRequest(new { Message = "Bạn đã nộp hồ sơ cho chiến dịch này rồi." });
            }

            string resumePath = "";
            string identityPath = "";

            try
            {
                if (dto.ResumeFile != null)
                    resumePath = await _fileStorage.SaveFileAsync(dto.ResumeFile, "resumes");

                if (dto.IdentityCardFile != null)
                    identityPath = await _fileStorage.SaveFileAsync(dto.IdentityCardFile, "identity_cards");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi khi tải lên tài liệu.", Detail = ex.Message });
            }

            var application = new Application
            {
                CandidateID = userId,
                CampaignID = dto.CampaignId,
                CurrentStage = RecruitmentStage.Review.ToString(),
                Status = ApplicationStatus.Pending.ToString(),
                AppliedAt = DateTime.UtcNow,
                ResumeUrl = resumePath,
                IdentityCardUrl = identityPath,
                Height = dto.Height,
                Weight = dto.Weight
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            await _auditService.LogActionAsync(User, "Application", application.ApplicationID, "SUBMIT", new { CampaignId = dto.CampaignId });

            try
            {
                var candidate = await _context.Users.FindAsync(userId);
                if (candidate != null)
                {
                    await _emailService.SendGeneralNotificationAsync(candidate.Email,
                        "Xác nhận nộp hồ sơ - CCRPMS",
                        $"Chào {candidate.FullName}, hồ sơ của bạn cho chiến dịch ID {dto.CampaignId} đã được ghi nhận.");
                }
            }
            catch { }

            return Ok(new { Message = "Nộp hồ sơ thành công!", ApplicationId = application.ApplicationID });
        }

        // --- 3. LẤY CHI TIẾT HỒ SƠ ---
        [Authorize(Roles = "Administrator,Recruiter")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplicationDetail(int id)
        {
            var app = await _context.Applications
                .Include(a => a.Candidate)
                .Include(a => a.Campaign)
                .FirstOrDefaultAsync(a => a.ApplicationID == id);

            if (app == null) return NotFound();

            var dto = new ApplicationDetailDto
            {
                ApplicationID = app.ApplicationID,
                CandidateName = app.Candidate.FullName,
                CandidateEmail = app.Candidate.Email,
                CampaignName = app.Campaign.Name,
                CurrentStage = app.CurrentStage,
                Status = app.Status,
                AppliedAt = app.AppliedAt,
                ResumeUrl = app.ResumeUrl,
                Height = app.Height,
                Weight = app.Weight
            };

            return Ok(dto);
        }

        public class ApplicationReviewInputDto
        {
            public string Status { get; set; } = string.Empty;
            public string Note { get; set; } = string.Empty;
        }

        // --- 4. DUYỆT HỒ SƠ ---
        [Authorize(Roles = "Administrator,Recruiter")]
        [HttpPost("review/{id}")]
        public async Task<IActionResult> ReviewApplication(int id, [FromBody] ApplicationReviewInputDto input)
        {
            var app = await _context.Applications.Include(a => a.Candidate).FirstOrDefaultAsync(a => a.ApplicationID == id);
            if (app == null) return NotFound(new { Message = "Không tìm thấy hồ sơ." });

            if (input.Status != ApplicationStatus.Approved.ToString() &&
                input.Status != ApplicationStatus.Rejected.ToString())
            {
                return BadRequest(new { Message = "Trạng thái không hợp lệ." });
            }

            app.Status = input.Status;

            if (input.Status == ApplicationStatus.Approved.ToString())
            {
                app.CurrentStage = RecruitmentStage.Interview.ToString();
            }
            else if (input.Status == ApplicationStatus.Rejected.ToString())
            {
                app.CurrentStage = RecruitmentStage.Closed.ToString();
            }

            await _context.SaveChangesAsync();

            try
            {
                if (app.Candidate != null)
                {
                    string subject = $"Cập nhật trạng thái hồ sơ #{id}";
                    string body = $"Chào {app.Candidate.FullName},\n\n" +
                                  $"Trạng thái hồ sơ của bạn đã chuyển sang: {input.Status}.\n" +
                                  $"Ghi chú từ tuyển dụng viên: {input.Note}\n\n" +
                                  $"Vui lòng đăng nhập hệ thống để xem chi tiết.";

                    await _emailService.SendGeneralNotificationAsync(app.Candidate.Email, subject, body);
                }
            }
            catch { }

            return Ok(new { Message = $"Đã cập nhật hồ sơ thành công: {input.Status}" });
        }

        // --- 5. LẤY DANH SÁCH PENDING ---
        [Authorize(Roles = "Administrator,Recruiter")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingApplications([FromQuery] int campaignId)
        {
            var apps = await _context.Applications
                .Include(a => a.Candidate)
                .Include(a => a.Campaign)
                .Where(a => a.CampaignID == campaignId && a.Status == ApplicationStatus.Pending.ToString())
                .Select(a => new ReviewApplicationDto
                {
                    ApplicationID = a.ApplicationID,
                    CandidateName = a.Candidate.FullName,
                    CampaignName = a.Campaign.Name,
                    AppliedAt = a.AppliedAt,
                    CurrentStage = a.CurrentStage,
                    Status = a.Status
                })
                .ToListAsync();

            return Ok(apps);
        }

        // --- 6. LẤY DANH SÁCH THEO GIAI ĐOẠN ---
        [Authorize(Roles = "Administrator,Recruiter")]
        [HttpGet("stage/{stageName}")]
        public async Task<IActionResult> GetApplicationsByStage(string stageName, [FromQuery] int campaignId)
        {
            var apps = await _context.Applications
                .Include(a => a.Candidate)
                .Include(a => a.Campaign)
                .Where(a => a.CampaignID == campaignId && a.CurrentStage == stageName)
                .Select(a => new ReviewApplicationDto
                {
                    ApplicationID = a.ApplicationID,
                    CandidateName = a.Candidate.FullName,
                    CampaignName = a.Campaign.Name,
                    AppliedAt = a.AppliedAt,
                    CurrentStage = a.CurrentStage,
                    Status = a.Status
                })
                .ToListAsync();

            return Ok(apps);
        }

        // --- 7. LẤY LỊCH SỬ ỨNG TUYỂN ---
        [Authorize(Roles = "Candidate")]
        [HttpGet("my-history")]
        public async Task<IActionResult> GetMyHistory()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            int userId = int.Parse(userIdStr);

            var history = await _context.Applications
                .Include(a => a.Campaign)
                .Where(a => a.CandidateID == userId)
                .OrderByDescending(a => a.AppliedAt)
                .Select(a => new
                {
                    a.ApplicationID,
                    CampaignName = a.Campaign.Name,
                    a.AppliedAt,
                    a.CurrentStage,
                    a.Status,
                    InterviewScore = _context.EvaluationScores
                        .Where(s => s.ApplicationID == a.ApplicationID && s.Criteria.Type == "Interview")
                        .Sum(s => (int?)s.Score) ?? 0
                })
                .ToListAsync();

            return Ok(history);
        }
    }
}