using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class EvaluationScore
    {
        [Key]
        public int ScoreID { get; set; }

        public int ApplicationID { get; set; }
        [ForeignKey("ApplicationID")]
        public Application Application { get; set; } = null!;

        public int CriteriaID { get; set; }
        [ForeignKey("CriteriaID")]
        public EvaluationCriteria Criteria { get; set; } = null!;

        public int RecruiterID { get; set; } // Người chấm
        [ForeignKey("RecruiterID")]
        public User Recruiter { get; set; } = null!;

        public double Score { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}