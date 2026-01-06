namespace CcrpmBackend.DTOs.Grading
{
    public class SubmitGradeDto
    {
        public int AttemptId { get; set; } // Map với AttemptID
        public double Score { get; set; }
        public string? Feedback { get; set; }
    }

    public class ReviewGradeDto
    {
        public int AttemptId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? Reason { get; set; }
    }

    public class GradingListItemDto
    {
        public int Id { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string TestTitle { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public double? ExaminerScore { get; set; }
        public string? ExaminerName { get; set; }
    }
}