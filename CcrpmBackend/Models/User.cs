namespace CcrpmBackend.Models;

public class User
{
    public bool IsActive { get; set; } = true;

    public int UserID { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }

    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? IdentificationNumber { get; set; } // CCCD/CMND
    public string? AvatarUrl { get; set; }

    // Nếu muốn lưu chiều cao cân nặng gắn liền với User luôn (thay vì Application)
    public double? Height { get; set; }
    public double? Weight { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}