namespace CcrpmBackend.DTOs.Application
{
    public class ApplicationDetailDto
    {
        public int ApplicationID { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string CandidateEmail { get; set; } = string.Empty;
        public string CampaignName { get; set; } = string.Empty;
        public string CurrentStage { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public string? ResumeUrl { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
    }
}