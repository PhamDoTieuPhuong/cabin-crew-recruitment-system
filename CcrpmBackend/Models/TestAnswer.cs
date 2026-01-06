using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class TestAnswer
    {
        [Key]
        public int AnswerID { get; set; }

        public int TestAttemptID { get; set; }
        [ForeignKey("TestAttemptID")]
        public TestAttempt TestAttempt { get; set; } = null!;

        public int QuestionID { get; set; }
        [ForeignKey("QuestionID")]
        public TestQuestion Question { get; set; } = null!;

        // Lưu OptionID đã chọn (nếu trắc nghiệm) hoặc câu trả lời text (nếu tự luận)
        public int? SelectedOptionID { get; set; }
        public string? TextAnswer { get; set; }
    }
}