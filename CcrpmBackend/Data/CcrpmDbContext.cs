using Microsoft.EntityFrameworkCore;
using CcrpmBackend.Models;

namespace CcrpmBackend.Data
{
    public class CcrpmDbContext : DbContext
    {
        public CcrpmDbContext(DbContextOptions<CcrpmDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<EvaluationCriteria> EvaluationCriteria { get; set; }
        public DbSet<EvaluationScore> EvaluationScores { get; set; }
        public DbSet<PromotionTest> PromotionTests { get; set; }
        public DbSet<TestQuestion> TestQuestions { get; set; }
        public DbSet<QuestionOption> QuestionOptions { get; set; }
        public DbSet<TestAttempt> TestAttempts { get; set; }
        public DbSet<TestAnswer> TestAnswers { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Role
            modelBuilder.Entity<UserRole>().HasKey(ur => ur.UserRoleID);
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserID);
            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.RoleID);

            // Application Relations
            modelBuilder.Entity<Application>()
                .HasOne(a => a.Candidate)
                .WithMany()
                .HasForeignKey(a => a.CandidateID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Campaign)
                .WithMany()
                .HasForeignKey(a => a.CampaignID)
                .OnDelete(DeleteBehavior.Restrict);

            // Promotion Test Relations
            modelBuilder.Entity<PromotionTest>()
                .HasOne(pt => pt.Campaign)
                .WithMany()
                .HasForeignKey(pt => pt.CampaignID)
                .OnDelete(DeleteBehavior.Cascade);

            // Test Question Relations
            modelBuilder.Entity<TestQuestion>()
                .HasOne(tq => tq.PromotionTest)
                .WithMany(pt => pt.Questions)
                .HasForeignKey(tq => tq.PromotionTestID)
                .OnDelete(DeleteBehavior.Cascade);

            // Evaluation Score Relations
            modelBuilder.Entity<EvaluationScore>()
                .HasOne(es => es.Recruiter)
                .WithMany()
                .HasForeignKey(es => es.RecruiterID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TestAttempt>()
            .HasOne(ta => ta.PromotionTest).WithMany().HasForeignKey(ta => ta.PromotionTestID).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TestAttempt>()
                .HasOne(ta => ta.Candidate).WithMany().HasForeignKey(ta => ta.CandidateID).OnDelete(DeleteBehavior.Cascade);

            // CẤU HÌNH QUAN TRỌNG ĐỂ SỬA LỖI:
            modelBuilder.Entity<TestAnswer>()
                .HasOne(ans => ans.TestAttempt).WithMany(ta => ta.Answers).HasForeignKey(ans => ans.TestAttemptID).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TestAnswer>()
                .HasOne(ans => ans.Question)
                .WithMany()
                .HasForeignKey(ans => ans.QuestionID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Schedule>()
            .HasOne(s => s.Application)
            .WithMany()
            .HasForeignKey(s => s.ApplicationID)
            .OnDelete(DeleteBehavior.Cascade); // Xóa Hồ sơ -> Xóa Lịch (OK)

            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.CreatorUser)
                .WithMany()
                .HasForeignKey(s => s.CreatorUserID)
                .OnDelete(DeleteBehavior.Restrict); // <--- QUAN TRỌNG: SỬA THÀNH RESTRICT

            // 10. AuditLog
            modelBuilder.Entity<AuditLog>()
                .HasOne(al => al.User)
                .WithMany()
                .HasForeignKey(al => al.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            // --- SEED DATA ---
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleID = 1, RoleName = "Administrator" },
                new Role { RoleID = 2, RoleName = "Recruiter" },
                new Role { RoleID = 3, RoleName = "Candidate" },
                new Role { RoleID = 4, RoleName = "Examiner" }
            );

            // Seed Evaluation Criteria (Đã sửa Type thành string)
            modelBuilder.Entity<EvaluationCriteria>().HasData(
                new EvaluationCriteria { CriteriaID = 1, Name = "Ngoại hình & Tác phong", Type = "Interview", MaxScore = 20, Description = "Đánh giá chiều cao, cân nặng, khuôn mặt, dáng đi." },
                new EvaluationCriteria { CriteriaID = 2, Name = "Tiếng Anh Giao tiếp", Type = "Interview", MaxScore = 30, Description = "Phát âm, từ vựng, phản xạ." },
                new EvaluationCriteria { CriteriaID = 3, Name = "Kỹ năng Giao tiếp & Ứng xử", Type = "Interview", MaxScore = 50, Description = "Thái độ, cách xử lý tình huống." }
            );
        }
    }
}