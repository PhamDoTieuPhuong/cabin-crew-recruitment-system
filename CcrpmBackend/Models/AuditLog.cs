namespace CcrpmBackend.Models;

public class AuditLog
{
    public int AuditLogID { get; set; }
    
    // User thực hiện hành động
    public int UserID { get; set; }
    public User User { get; set; } = null!;
    
    public string EntityType { get; set; } = string.Empty; // Ví dụ: "Application", "Campaign", "Schedule"
    public int EntityID { get; set; } 
    public string Action { get; set; } = string.Empty; // Ví dụ: "CREATE", "UPDATE_STATUS", "CANCEL"
    public string Changes { get; set; } = string.Empty; // JSON string của old/new values
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}