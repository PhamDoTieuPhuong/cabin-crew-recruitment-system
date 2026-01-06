using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using CcrpmBackend.DTOs.Campaign;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using CcrpmBackend.Services;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignController : ControllerBase
    {
        private readonly CcrpmDbContext _context;
        private readonly IAuditService _auditService;

        public CampaignController(CcrpmDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        // [GET] Lấy danh sách
        [HttpGet]
        public async Task<IActionResult> GetCampaigns([FromQuery] string? type)
        {
            var query = _context.Campaigns.AsQueryable();

            if (!string.IsNullOrEmpty(type) && type != "all")
            {
                query = query.Where(c => c.Type == type);
            }

            var campaigns = await query.OrderByDescending(c => c.CreatedAt)
                .Select(c => new CampaignDto
                {
                    CampaignID = c.CampaignID,
                    Name = c.Name,
                    Description = c.Description,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Type = c.Type,
                    IsActive = c.IsActive,
                    TargetQuantity = c.TargetQuantity,
                    CreatedAt = c.CreatedAt
                }).ToListAsync();

            return Ok(campaigns);
        }

        // [GET] Lấy chi tiết
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCampaign(int id)
        {
            var c = await _context.Campaigns.FindAsync(id);
            if (c == null) return NotFound();

            return Ok(new CampaignDto
            {
                CampaignID = c.CampaignID,
                Name = c.Name,
                Description = c.Description,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Type = c.Type,
                IsActive = c.IsActive,
                TargetQuantity = c.TargetQuantity,
                CreatedAt = c.CreatedAt
            });
        }

        // [POST] Tạo mới
        [Authorize(Roles = "Administrator")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateCampaign([FromBody] CreateCampaignDto dto)
        {
            if (dto.StartDate >= dto.EndDate)
                return BadRequest(new { Message = "Ngày kết thúc phải sau ngày bắt đầu." });

            var campaign = new Campaign
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Type = dto.Type,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                TargetQuantity = dto.TargetQuantity
            };

            _context.Campaigns.Add(campaign);
            await _context.SaveChangesAsync();

            await _auditService.LogActionAsync(User, "Campaign", campaign.CampaignID, "CREATE", new { Name = campaign.Name });

            return Ok(new { Message = "Tạo chiến dịch thành công!", CampaignId = campaign.CampaignID });
        }

        // [PUT] Cập nhật
        [Authorize(Roles = "Administrator")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCampaign(int id, [FromBody] CreateCampaignDto dto)
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null) return NotFound(new { Message = "Không tìm thấy chiến dịch." });

            campaign.Name = dto.Name;
            campaign.Description = dto.Description;
            campaign.StartDate = dto.StartDate;
            campaign.EndDate = dto.EndDate;
            campaign.Type = dto.Type;
            campaign.TargetQuantity = dto.TargetQuantity;

            await _context.SaveChangesAsync();

            await _auditService.LogActionAsync(User, "Campaign", id, "UPDATE", new { NewName = dto.Name });

            return Ok(new { Message = "Cập nhật chiến dịch thành công!" });
        }

        // [PATCH] Đổi trạng thái
        [HttpPatch("{id}/toggle-status")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null) return NotFound(new { Message = "Không tìm thấy chiến dịch." });

            campaign.IsActive = !campaign.IsActive;
            await _context.SaveChangesAsync();

            await _auditService.LogActionAsync(User, "Campaign", id, "TOGGLE_STATUS", new { NewStatus = campaign.IsActive });

            return Ok(new { Message = "Cập nhật trạng thái thành công!", IsActive = campaign.IsActive });
        }

        // --- [DELETE] XÓA CHIẾN DỊCH (Đây là phần bạn đang thiếu) ---
        [Authorize(Roles = "Administrator")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCampaign(int id)
        {
            var campaign = await _context.Campaigns.FindAsync(id);
            if (campaign == null) return NotFound(new { Message = "Không tìm thấy chiến dịch." });

            try
            {
                _context.Campaigns.Remove(campaign);
                await _context.SaveChangesAsync();

                // Ghi Log Audit
                await _auditService.LogActionAsync(User, "Campaign", id, "DELETE", new { Name = campaign.Name });

                return Ok(new { Message = "Xóa chiến dịch thành công!" });
            }
            catch (DbUpdateException)
            {
                // Lỗi này xảy ra nếu chiến dịch đã có dữ liệu liên kết (ví dụ: Applications)
                return BadRequest(new { Message = "Không thể xóa chiến dịch này vì đã có dữ liệu liên quan (Hồ sơ ứng viên, v.v)." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}