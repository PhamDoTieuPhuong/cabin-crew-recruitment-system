using System.ComponentModel.DataAnnotations;
using CcrpmBackend.Models; // Để sử dụng Enum QuestionType

namespace CcrpmBackend.DTOs.Promotion
{
    public class CreateQuestionDto
    {
        // Nếu bạn cần dùng DTO này cho cả API thêm câu hỏi lẻ, có thể giữ TestID (nullable)
        // Nhưng với luồng "Tạo Đề Thi" lồng nhau, trường này không bắt buộc.
        public int? TestID { get; set; } 

        [Required(ErrorMessage = "Nội dung câu hỏi không được để trống.")]
        public string QuestionText { get; set; } = string.Empty; // Sửa Content -> QuestionText
        
        [Required(ErrorMessage = "Điểm câu hỏi không được để trống.")]
        [Range(1, 1000, ErrorMessage = "Điểm câu hỏi phải là số dương.")]
        public int Points { get; set; } // Sửa Score -> Points

        // Thêm trường Type để phân loại (0: Trắc nghiệm, 1: Tự luận)
        public QuestionType Type { get; set; } 

        public List<QuestionOptionDto> Options { get; set; } = new List<QuestionOptionDto>();
    }
}