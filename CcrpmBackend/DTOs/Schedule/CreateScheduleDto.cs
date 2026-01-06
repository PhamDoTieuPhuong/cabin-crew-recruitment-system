using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Schedule
{
    public class CreateScheduleDto
    {
        [Required]
        public int ApplicationId { get; set; } // Thêm trường này

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty; // Thêm trường này

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public string Location { get; set; } = string.Empty;
        
        [Required]
        public string Type { get; set; } = "Interview"; // Thêm trường này
    }
}