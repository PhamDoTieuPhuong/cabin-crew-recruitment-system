namespace CcrpmBackend.Models
{
    public class TestExaminer
    {
        public int Id { get; set; }
        public int CampaignId { get; set; }
        
        // Khởi tạo string.Empty để fix lỗi CS8618
        public string ExaminerId { get; set; } = string.Empty; 
        
        // Nếu có Navigation Property
        // public virtual User Examiner { get; set; } = null!;
    }
}