using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CcrpmBackend.Data;
using CcrpmBackend.Models;
using CcrpmBackend.DTOs.Promotion;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public PromotionController(CcrpmDbContext context)
        {
            _context = context;
        }

        // 1. LẤY DANH SÁCH BÀI THI (Cho Admin quản lý)
        [HttpGet("all")]
        public async Task<IActionResult> GetAllTests()
        {
            var tests = await _context.PromotionTests
                .Include(t => t.Campaign)
                .Select(t => new
                {
                    t.TestID,
                    t.TestName,
                    CampaignName = t.Campaign.Name,
                    t.DurationMinutes,
                    t.TotalQuestions,
                    t.IsActive
                })
                .ToListAsync();
            return Ok(tests);
        }

        // 2. TẠO BÀI THI MỚI (Kèm câu hỏi)
        [HttpPost("create")]
        public async Task<IActionResult> CreateTest([FromBody] CreatePromotionTestDto dto)
        {
            // 1. Tạo bài thi
            var test = new PromotionTest
            {
                CampaignID = dto.CampaignId,
                TestName = dto.TestName,
                Description = dto.Description,
                DurationMinutes = dto.DurationMinutes,
                PassingScore = dto.PassingScore,
                TotalQuestions = dto.Questions.Count,
                IsActive = true
            };

            _context.PromotionTests.Add(test);
            await _context.SaveChangesAsync(); // Lưu để lấy TestID

            // 2. Tạo câu hỏi & đáp án
            foreach (var qDto in dto.Questions)
            {
                var question = new TestQuestion
                {
                    PromotionTestID = test.TestID,
                    QuestionText = qDto.QuestionText,
                    Points = qDto.Points,
                    Type = qDto.Type
                };
                _context.TestQuestions.Add(question);
                await _context.SaveChangesAsync(); // Lưu để lấy QuestionID

                // Nếu là Trắc nghiệm, lưu thêm Options
                if (qDto.Type == QuestionType.MultipleChoice && qDto.Options != null)
                {
                    foreach (var optDto in qDto.Options)
                    {
                        _context.QuestionOptions.Add(new QuestionOption
                        {
                            QuestionID = question.QuestionID,
                            OptionText = optDto.OptionText,
                            IsCorrect = optDto.IsCorrect
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Tạo bài thi thành công!", testId = test.TestID });
        }
        
        // 3. XÓA BÀI THI
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTest(int id)
        {
            var test = await _context.PromotionTests.FindAsync(id);
            if (test == null) return NotFound();
            _context.PromotionTests.Remove(test);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa bài thi." });
        }
    }
}