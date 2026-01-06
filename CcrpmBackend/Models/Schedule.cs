using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CcrpmBackend.Models
{
    public class Schedule
    {
        [Key]
        public int ScheduleID { get; set; }

        public int ApplicationID { get; set; }
        [ForeignKey("ApplicationID")]
        public Application Application { get; set; } = null!;

        public int CreatorUserID { get; set; }
        [ForeignKey("CreatorUserID")]
        public User CreatorUser { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty; // Thêm trường này
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Location { get; set; } = string.Empty;
        
        public string Type { get; set; } = "Interview"; // Interview, HealthCheck
        public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}