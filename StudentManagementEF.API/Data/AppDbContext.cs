using Microsoft.EntityFrameworkCore;
using StudentManagementEF.Models;

namespace StudentManagementEF.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Account> Accounts => Set<Account>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Accounts (Fluent API) ----------
            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("Accounts", t =>
                    t.HasCheckConstraint("CK_Accounts_Designation",
                        "[Designation] IN ('Student','Teacher')"));

                entity.HasKey(a => a.AccountId);
                entity.Property(a => a.DOB).HasColumnType("date");
                entity.Property(a => a.PasswordHash).HasMaxLength(500);
                entity.HasIndex(a => a.Email).IsUnique();
            });

            // ---------- Students (Fluent API + seed data) ----------
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Students");
                entity.HasKey(s => s.StudentId);
                entity.HasIndex(s => s.Email).IsUnique();

                entity.HasData(
                    new Student { StudentId = 1, Name = "Arun Kumar", Age = 21, Email = "arun.kumar@example.com", Course = "Computer Science" },
                    new Student { StudentId = 2, Name = "Priya Sharma", Age = 22, Email = "priya.sharma@example.com", Course = "Mathematics" },
                    new Student { StudentId = 3, Name = "Ravi Verma", Age = 20, Email = "ravi.verma@example.com", Course = "Physics" }
                );
            });
        }
    }
}
