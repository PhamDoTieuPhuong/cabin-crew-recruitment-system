using CcrpmBackend.Models; // ĐÃ THÊM: Cần thiết để nhận diện lớp Schedule
using System.Threading.Tasks;

namespace CcrpmBackend.Services
{
    public interface INotificationService
    {
        // Gửi thông báo khi lịch được tạo/cập nhật
        Task SendScheduleNotificationAsync(Schedule schedule, string recipientEmail, string actionType);
        
        // Gửi thông báo chung
        Task SendGeneralNotificationAsync(string recipientEmail, string subject, string body);
    }
}