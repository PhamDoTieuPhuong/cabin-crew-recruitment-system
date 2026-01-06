using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs.Promotion
{
    public class AnswerDto
    {
        [Required]
        public int QuestionID { get; set; }
        
        // ID của lựa chọn mà Candidate đã chọn
        [Required]
        public int SelectedOptionID { get; set; }
    }
}