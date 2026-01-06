using System;

namespace CcrpmBackend.DTOs.Candidate
{
    public class CandidateDashboardDto
    {
        // Khởi tạo giá trị mặc định để tránh lỗi CS8618
        public string FullName { get; set; } = string.Empty;
        public string CandidateCode { get; set; } = string.Empty;

        // Cho phép null (dấu ?) vì ứng viên mới có thể chưa nộp hồ sơ hoặc chưa có lịch
        public ApplicationStatusDto? LatestApplication { get; set; }
        public ScheduleDto? UpcomingSchedule { get; set; }
    }

    public class ApplicationStatusDto
    {
        public int ApplicationId { get; set; }
        public string CampaignName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime SubmissionDate { get; set; }
    }

    public class ScheduleDto
    {
        public string Title { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public string Location { get; set; } = string.Empty;
    }
}