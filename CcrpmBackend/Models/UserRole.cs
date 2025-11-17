public class UserRole
{
    public int UserRoleID { get; set; }

    // Khóa ngoại đến bảng Users
    public int UserID { get; set; }
    public User User { get; set; }

    // Khóa ngoại đến bảng Roles
    public int RoleID { get; set; }
    public Role Role { get; set; }
}