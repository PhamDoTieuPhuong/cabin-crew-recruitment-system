using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class TestQuestion
    {
        [Key]
        public int QuestionID { get; set; }

        public int PromotionTestID { get; set; }
        [ForeignKey("PromotionTestID")]
        public PromotionTest PromotionTest { get; set; } = null!;

        public string QuestionText { get; set; } = string.Empty;
        public string QuestionType { get; set; } = "MultipleChoice"; // MultipleChoice, Essay
        public int Points { get; set; } = 1;

        public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
        public QuestionType Type { get; set; }
    }
}