public class User
{
    public int UserID { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string FullName { get; set; }
    public string? PhoneNumber { get; set; } // Có thể null
    public DateTime CreatedAt { get; set; }

    // Dùng để liên kết với các vai trò (từ bảng user_roles)
    public ICollection<UserRole> UserRoles { get; set; }
}