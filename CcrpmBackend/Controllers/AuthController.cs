using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

// --- DỮ LIỆU GIẢ LẬP (Thay thế cho Database) ---
public static class MockDatabase
{
    // Lưu trữ tên ứng viên đã đăng ký: Key là Email, Value là FullName
    public static Dictionary<string, string> RegisteredUsers = new Dictionary<string, string>();
}

public class RegisterDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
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
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterDto data)
    {
        // Giả lập lưu vào DB
        if (MockDatabase.RegisteredUsers.ContainsKey(data.Email))
        {
            return BadRequest(new { message = "Email đã tồn tại" });
        }
        
        // LƯU HỌ VÀ TÊN THẬT TỪ FORM ĐĂNG KÝ
        MockDatabase.RegisteredUsers.Add(data.Email, data.FullName);
        
        return Ok(new { message = "Đăng ký thành công" });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto data)
    {
        var userEmail = data.Email;
        var token = $"day_la_jwt_token_cho_{userEmail}"; 
        
        // 1. TÌM HỌ VÀ TÊN THẬT TỪ DỮ LIỆU ĐĂNG KÝ
        string fullName = "Người dùng chưa đăng ký";
        if (MockDatabase.RegisteredUsers.TryGetValue(userEmail, out string registeredName))
        {
             fullName = registeredName; // Lấy tên đã đăng ký
        }
        else if (userEmail.ToLower() == "admin@ccrpms.com") 
        {
             fullName = "Quản trị viên Hệ thống"; // Tên Admin
        }
        else if (userEmail.ToLower() == "recruiter@ccrpms.com") 
        {
             fullName = "Giám khảo Tuyển dụng"; // Tên Recruiter
        }


        // 2. Trả về token VÀ fullName
        return Ok(new { token = token, fullName = fullName });
    }
}