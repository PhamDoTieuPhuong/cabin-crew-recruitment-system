using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Campaign
{
    public class CreateCampaignDto
    {
        [Required(ErrorMessage = "Tên chiến dịch là bắt buộc.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mô tả là bắt buộc.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Ngày kết thúc là bắt buộc.")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Loại chiến dịch là bắt buộc (Recruitment/Promotion).")]
        public string Type { get; set; } = "Recruitment"; // Recruitment hoặc Promotion

        // --- BỔ SUNG THUỘC TÍNH THIẾU ---
        [Range(1, int.MaxValue, ErrorMessage = "Mục tiêu số lượng phải lớn hơn 0.")]
        public int TargetQuantity { get; set; }
    }
}