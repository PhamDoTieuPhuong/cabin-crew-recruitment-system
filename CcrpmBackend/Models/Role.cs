public class Role
{
    public int RoleID { get; set; }
    public string RoleName { get; set; }

    // Một Role có thể thuộc về nhiều UserRoles
    public ICollection<UserRole> UserRoles { get; set; }
}