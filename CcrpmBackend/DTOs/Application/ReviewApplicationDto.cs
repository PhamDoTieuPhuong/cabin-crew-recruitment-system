namespace CcrpmBackend.DTOs.Application
{
    public class ReviewApplicationDto
    {
        public int ApplicationID { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string CampaignName { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public string CurrentStage { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}