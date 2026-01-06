using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class QuestionOption
    {
        [Key]
        public int OptionID { get; set; }

        public int QuestionID { get; set; }
        [ForeignKey("QuestionID")]
        public TestQuestion Question { get; set; } = null!;

        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}