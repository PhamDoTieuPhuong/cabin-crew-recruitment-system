namespace CcrpmBackend.Models
{
    // --- CÁC ENUM CŨ CỦA HỆ THỐNG ---
    public enum AppRole
    {
        Administrator,
        Recruiter,
        Candidate,
        Examiner
    }

    public enum ApplicationStatus
    {
        Pending,    // Chờ duyệt
        Approved,   // Đã duyệt hồ sơ
        Rejected,   // Từ chối
        Passed,     // Đậu vòng thi
        Failed      // Trượt
    }

    public enum RecruitmentStage
    {
        Review,     // Vòng hồ sơ
        Interview,  // Vòng phỏng vấn
        Exam,       // Vòng thi viết/online
        Offer,      // Đề nghị nhận việc
        Closed      // Kết thúc
    }

    // --- CÁC ENUM MỚI CHO TÍNH NĂNG CHẤM THI ---
    public enum QuestionType
    {
        MultipleChoice = 0,
        Essay = 1 
    }

    public enum GradingStatus
    {
        NotStarted = 0,
        PendingGrading = 1,
        PendingApproval = 2,
        Completed = 3,
        Rejected = 4
    }
}