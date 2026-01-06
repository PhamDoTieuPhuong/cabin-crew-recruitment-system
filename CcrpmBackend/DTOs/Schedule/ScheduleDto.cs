namespace CcrpmBackend.DTOs.Schedule
{
    public class ScheduleDto
    {
        public int ScheduleID { get; set; }
        public int ApplicationID { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string CampaignName { get; set; } = string.Empty; // Thêm trường này
        
        public string Title { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Location { get; set; } = string.Empty;
        
        public string Type { get; set; } = string.Empty;   // Thêm trường này
        public string Status { get; set; } = string.Empty; // Thêm trường này
    }
}