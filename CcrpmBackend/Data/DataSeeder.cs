using CcrpmBackend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CcrpmBackend.Data
{
    public class DataSeeder
    {
        public static async Task SeedAdminUserAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CcrpmDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

            // 1. Đảm bảo Database đã được tạo
            await context.Database.MigrateAsync();

            // 2. Kiểm tra xem đã có tài khoản Admin nào chưa (Dựa vào RoleID = 1 là Administrator)
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Administrator");
            if (adminRole == null) return; // Nếu chưa có Role thì không tạo được User

            // Kiểm tra xem đã có user nào có quyền Admin chưa
            var hasAdmin = await context.UserRoles.AnyAsync(ur => ur.RoleID == adminRole.RoleID);

            if (!hasAdmin)
            {
                // 3. Tạo tài khoản Admin mặc định
                var adminUser = new User
                {
                    Email = "admin@ccrpms.com", // Email đăng nhập mặc định
                    FullName = "Super Administrator",
                    PhoneNumber = "0900000000",
                    CreatedAt = DateTime.UtcNow
                };

                // Mã hóa mật khẩu mặc định (Ví dụ: Admin@123)
                adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin@123");

                context.Users.Add(adminUser);
                await context.SaveChangesAsync(); // Lưu để lấy UserID

                // 4. Gán quyền Administrator
                var userRole = new UserRole
                {
                    UserID = adminUser.UserID,
                    RoleID = adminRole.RoleID
                };

                context.UserRoles.Add(userRole);
                await context.SaveChangesAsync();
            }
        }
    }
}