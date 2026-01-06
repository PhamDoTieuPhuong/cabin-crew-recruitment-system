using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Evaluation
{
    public class CreateCriteriaDto
    {
        [Required]
        public string Name { get; set; } = string.Empty; // Ví dụ: "Ngoại hình"

        public string Description { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int MaxScore { get; set; }

        [Required]
        public string Type { get; set; } = string.Empty; // "Interview", "Exam"
    }
}