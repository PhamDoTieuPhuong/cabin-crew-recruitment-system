using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Evaluation
{
    public class SubmitEvaluationDto
    {
        [Required]
        public int ApplicationId { get; set; } // Thêm trường này

        [Required]
        public string FinalStatus { get; set; } = string.Empty; // Pass/Fail

        public List<EvaluationScoreDto> Scores { get; set; } = new List<EvaluationScoreDto>();
    }
}