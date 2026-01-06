using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Promotion
{
    public class SubmitTestDto
    {
        [Required]
        public int TestId { get; set; } // SỬA: Đổi từ AttemptID -> TestId
        
        [Required]
        public List<CandidateAnswerDto> Answers { get; set; } = new List<CandidateAnswerDto>();
    }

    // Bổ sung class con này nếu chưa có file riêng
    public class CandidateAnswerDto
    {
        public int QuestionId { get; set; }
        public int SelectedOptionId { get; set; }
    }
}