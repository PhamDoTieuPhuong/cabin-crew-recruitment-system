using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class TestAttempt
    {
        [Key]
        public int AttemptID { get; set; } // Giữ nguyên ID gốc

        public int PromotionTestID { get; set; } // Dùng ID hoa
        [ForeignKey("PromotionTestID")]
        public PromotionTest PromotionTest { get; set; } = null!;

        public int CandidateID { get; set; } // Dùng CandidateID thay vì UserId
        [ForeignKey("CandidateID")]
        public User Candidate { get; set; } = null!; // Dùng Candidate thay vì User

        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public DateTime? EndTime { get; set; }
        
        public double Score { get; set; } // Tổng điểm (đổi từ TotalScore cho ngắn gọn hoặc map lại)
        public bool IsPassed { get; set; } = false;

        public ICollection<TestAnswer> Answers { get; set; } = new List<TestAnswer>();

        // --- CÁC TRƯỜNG MỚI (Grading) ---
        public GradingStatus GradingStatus { get; set; } = GradingStatus.NotStarted;
        public double? ExaminerScore { get; set; }
        public string? ExaminerFeedback { get; set; }
        public string? ExaminerId { get; set; }
        public string? AdminReviewNote { get; set; }
        public string? AdminReviewerId { get; set; }
    }
}