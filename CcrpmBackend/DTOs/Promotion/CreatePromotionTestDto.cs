using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Promotion
{
    public class CreatePromotionTestDto
    {
        [Required]
        public int CampaignId { get; set; }

        [Required]
        public string TestName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public int DurationMinutes { get; set; }

        [Required]
        public int PassingScore { get; set; }

        public int TotalQuestions { get; set; } = 0;
        public bool IsActive { get; set; } = true;

        // --- BỔ SUNG LẠI THUỘC TÍNH NÀY ---
        public List<CreateQuestionDto> Questions { get; set; } = new List<CreateQuestionDto>();
    }
}