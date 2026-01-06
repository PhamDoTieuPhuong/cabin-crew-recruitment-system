using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class Application
    {
        [Key]
        public int ApplicationID { get; set; }

        public int CandidateID { get; set; }
        [ForeignKey("CandidateID")]
        public User Candidate { get; set; } = null!;

        public int CampaignID { get; set; }
        [ForeignKey("CampaignID")]
        public Campaign Campaign { get; set; } = null!;

        public string CurrentStage { get; set; } = "Review"; // Review, Exam, Interview, Final
        public string Status { get; set; } = "Pending";      // Pending, Approved, Rejected
        
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public string? ResumeUrl { get; set; }
        public string? IdentityCardUrl { get; set; }
        
        public double Height { get; set; }
        public double Weight { get; set; }
    }
}