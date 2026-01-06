using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class Campaign
    {
        [Key]
        public int CampaignID { get; set; }

        // Đã đổi từ CampaignName -> Name
        [Required]
        public string Name { get; set; } = string.Empty;

        // Thêm trường Description mới
        public string Description { get; set; } = string.Empty;

        // Đã đổi từ CampaignType -> Type
        [Required]
        public string Type { get; set; } = string.Empty; 

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public int TargetQuantity { get; set; } 
        
        // Tạm thời comment quan hệ User để tránh lỗi khi tạo chiến dịch mà chưa có token user
        // public int? CreatedByUserID { get; set; }
        // public User? CreatedByUser { get; set; }
    }
}