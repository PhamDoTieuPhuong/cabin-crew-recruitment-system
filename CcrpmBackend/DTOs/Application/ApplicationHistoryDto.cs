namespace CcrpmBackend.DTOs.Application
{
    public class ApplicationHistoryDto
    {
        public int ApplicationID { get; set; }
        public string CampaignName { get; set; } = string.Empty;
        public DateTime SubmissionDate { get; set; }
        public string Status { get; set; } = string.Empty; // Trạng thái (ví dụ: Submitted, UnderReview)
        public string? ReviewNotes { get; set; } // Ghi chú xem xét nếu có
    }
}