namespace CcrpmBackend.DTOs.Campaign
{
    public class CampaignDto
    {
        public int CampaignID { get; set; }
        public string Name { get; set; } = string.Empty; // Đã đổi từ CampaignName
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Type { get; set; } = string.Empty; // Đã đổi từ CampaignType
        public bool IsActive { get; set; }
        
        public DateTime CreatedAt { get; set; } // Thêm trường này
        public int TargetQuantity { get; set; } // Thêm trường này
        public string CreatedByFullName { get; set; } = "System"; // Giá trị mặc định vì chưa có User relation

        public string Status 
        { 
            get 
            {
                if (!IsActive) return "Closed";
                var now = DateTime.UtcNow;
                if (now < StartDate) return "Upcoming";
                if (now > EndDate) return "Closed";
                return "Open";
            }
        }
    }
}