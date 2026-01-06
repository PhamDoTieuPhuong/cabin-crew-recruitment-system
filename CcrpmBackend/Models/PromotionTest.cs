using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class PromotionTest
    {
        [Key]
        public int TestID { get; set; }

        public int CampaignID { get; set; }
        [ForeignKey("CampaignID")]
        public Campaign Campaign { get; set; } = null!;

        public string TestName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        public int DurationMinutes { get; set; }
        public int PassingScore { get; set; }
        public int TotalQuestions { get; set; } = 0;
        
        public bool IsActive { get; set; } = true;

        public ICollection<TestQuestion> Questions { get; set; } = new List<TestQuestion>();
    }
}