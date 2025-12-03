using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

// --- DỮ LIỆU GIẢ LẬP (Thay thế cho Database) ---
public static class MockDatabase
{
    // Key: Email (string), Value: Tuple<FullName, RoleName>
    public static Dictionary<string, (string FullName, string Role)> RegisteredUsers = new Dictionary<string, (string, string)>
    {
        // Tài khoản Giám khảo và Quản trị viên (đã được cấp quyền từ trước)
        {"admin@ccrpms.com", ("Admin Tuyển dụng", "Admin")},
        {"recruiter@ccrpms.com", ("Giám khảo A", "Recruiter")},
        // Tài khoản Ứng viên Mẫu
        {"candidate@ccrpms.com", ("Ứng viên Mẫu", "Candidate")}
    };
}

// --- DATA TRANSFER OBJECTS (DTOs) ---

public class RegisterDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    // TRƯỜNG MỚI: Nhận vai trò từ form Đăng ký (mặc định là Candidate)
    public string Role { get; set; } 
}

public class LoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    /// <summary>
    /// Giả lập Đăng ký người dùng mới.
    /// </summary>
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterDto data)
    {
        var userEmail = data.Email.ToLower();
        
        // Chỉ cho phép đăng ký vai trò Candidate (hoặc vai trò được chọn nếu không bị disabled)
        string effectiveRole = data.Role ?? "Candidate";
        
        if (effectiveRole != "Candidate")
        {
            return Unauthorized(new { message = "Vai trò này phải được Quản trị viên cấp." });
        }
        
        // Giả lập kiểm tra và lưu vào DB
        if (MockDatabase.RegisteredUsers.ContainsKey(userEmail))
        {
            return BadRequest(new { message = "Email đã tồn tại trong hệ thống." });
        }
        
        // LƯU HỌ VÀ TÊN VÀ VAI TRÒ
        MockDatabase.RegisteredUsers.Add(userEmail, (data.FullName, effectiveRole));
        
        return Ok(new { message = "Đăng ký tài khoản ứng viên thành công" });
    }

    /// <summary>
    /// Giả lập Đăng nhập, trả về Token và Vai trò (Role).
    /// </summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto data)
    {
        var userEmail = data.Email.ToLower();
        
        // GIẢ LẬP XÁC THỰC: Bỏ qua kiểm tra mật khẩu
        
        // 1. TÌM TÊN VÀ VAI TRÒ TỪ DỮ LIỆU GIẢ LẬP
        if (MockDatabase.RegisteredUsers.TryGetValue(userEmail, out var userData))
        {
            string fullName = userData.FullName;
            string role = userData.Role;
            string token = $"jwt_token_cho_{userEmail}_{role}"; 
            
            // 2. TRẢ VỀ VAI TRÒ (ROLE) VÀ TÊN
            return Ok(new 
            { 
                token = token, 
                fullName = fullName,
                role = role // TRƯỜNG QUAN TRỌNG CHO PHÂN QUYỀN VÀ CHUYỂN HƯỚNG
            });
        }

        // Nếu không tìm thấy
        return Unauthorized(new { message = "Email hoặc mật khẩu không đúng." });
    }
}