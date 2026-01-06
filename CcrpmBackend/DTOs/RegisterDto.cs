using System.ComponentModel.DataAnnotations;

namespace CcrpmBackend.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Email là bắt buộc.")]
        [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ và tên là bắt buộc.")]
        public string FullName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        // Mặc định là Candidate nếu không được chỉ định
        public string Role { get; set; } = "Candidate"; 
    }
}