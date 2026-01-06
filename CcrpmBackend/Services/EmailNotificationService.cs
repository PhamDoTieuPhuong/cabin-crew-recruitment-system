using CcrpmBackend.Data;
using CcrpmBackend.Models;

namespace CcrpmBackend.Services
{
    public class EmailNotificationService : INotificationService
    {
        private readonly ILogger<EmailNotificationService> _logger;
        private readonly IServiceScopeFactory _scopeFactory; // Dùng ScopeFactory để gọi DbContext trong Service

        public EmailNotificationService(ILogger<EmailNotificationService> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        private async Task SaveToDatabase(string email, string title, string message)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<CcrpmDbContext>();
                // Tìm UserID từ Email
                var user = context.Users.FirstOrDefault(u => u.Email == email);
                if (user != null)
                {
                    context.Notifications.Add(new Notification
                    {
                        UserID = user.UserID,
                        Title = title,
                        Message = message,
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    });
                    await context.SaveChangesAsync();
                }
            }
        }

        public async Task SendScheduleNotificationAsync(Schedule schedule, string recipientEmail, string actionType)
        {
            var subject = $"[Lịch hẹn] {schedule.Title}";
            var body = $"Lịch hẹn của bạn đã được {actionType} lúc {schedule.StartTime}. Địa điểm: {schedule.Location}";
            
            _logger.LogInformation($"Gửi Email tới {recipientEmail}: {body}");
            await SaveToDatabase(recipientEmail, subject, body); // Lưu DB
        }

        public async Task SendGeneralNotificationAsync(string recipientEmail, string subject, string body)
        {
            _logger.LogInformation($"Gửi Email tới {recipientEmail}: {body}");
            await SaveToDatabase(recipientEmail, subject, body); // Lưu DB
        }
    }
}