using Microsoft.EntityFrameworkCore;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.DAL.Context;

/// <summary>
/// Main database context for School Automation System
/// </summary>
public class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<StudentParent> StudentParents => Set<StudentParent>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<TeacherCourse> TeacherCourses => Set<TeacherCourse>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Fee> Fees => Set<Fee>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Student configuration
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId);
            entity.Property(e => e.TcNo).HasMaxLength(11).IsRequired();
            entity.HasIndex(e => e.TcNo).IsUnique();
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Surname).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Active");

            entity.HasOne(e => e.Class)
                  .WithMany(c => c.Students)
                  .HasForeignKey(e => e.ClassId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Parent configuration
        modelBuilder.Entity<Parent>(entity =>
        {
            entity.HasKey(e => e.ParentId);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Surname).HasMaxLength(50).IsRequired();
        });

        // StudentParent configuration (Many-to-Many)
        modelBuilder.Entity<StudentParent>(entity =>
        {
            entity.HasKey(e => e.StudentParentId);
            entity.HasIndex(e => new { e.StudentId, e.ParentId }).IsUnique();

            entity.HasOne(e => e.Student)
                  .WithMany(s => s.StudentParents)
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Parent)
                  .WithMany(p => p.StudentParents)
                  .HasForeignKey(e => e.ParentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Teacher configuration
        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Surname).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Active");

            entity.HasOne(e => e.User)
                  .WithOne(u => u.Teacher)
                  .HasForeignKey<Teacher>(e => e.UserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Class configuration
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId);
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Capacity).HasDefaultValue(30);
        });

        // Course configuration
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId);
            entity.Property(e => e.CourseName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CourseCode).HasMaxLength(20);
        });

        // TeacherCourse configuration (Many-to-Many)
        modelBuilder.Entity<TeacherCourse>(entity =>
        {
            entity.HasKey(e => e.TeacherCourseId);
            entity.HasIndex(e => new { e.TeacherId, e.CourseId }).IsUnique();

            entity.HasOne(e => e.Teacher)
                  .WithMany(t => t.TeacherCourses)
                  .HasForeignKey(e => e.TeacherId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Course)
                  .WithMany(c => c.TeacherCourses)
                  .HasForeignKey(e => e.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Schedule configuration
        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId);

            entity.HasOne(e => e.Class)
                  .WithMany(c => c.Schedules)
                  .HasForeignKey(e => e.ClassId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Course)
                  .WithMany(c => c.Schedules)
                  .HasForeignKey(e => e.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Teacher)
                  .WithMany(t => t.Schedules)
                  .HasForeignKey(e => e.TeacherId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Attendance configuration
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId);
            entity.HasIndex(e => new { e.StudentId, e.Date }).IsUnique();

            entity.HasOne(e => e.Student)
                  .WithMany(s => s.Attendances)
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.RecordedByUser)
                  .WithMany()
                  .HasForeignKey(e => e.RecordedBy)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Exam configuration
        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.ExamId);
            entity.Property(e => e.ExamName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ExamType).HasMaxLength(50).IsRequired();
            entity.Property(e => e.MaxScore).HasPrecision(5, 2).HasDefaultValue(100);
            entity.Property(e => e.Weight).HasPrecision(5, 2).HasDefaultValue(1);

            entity.HasOne(e => e.Course)
                  .WithMany(c => c.Exams)
                  .HasForeignKey(e => e.CourseId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Class)
                  .WithMany(c => c.Exams)
                  .HasForeignKey(e => e.ClassId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Grade configuration
        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId);
            entity.HasIndex(e => new { e.ExamId, e.StudentId }).IsUnique();
            entity.Property(e => e.Score).HasPrecision(5, 2);

            entity.HasOne(e => e.Exam)
                  .WithMany(ex => ex.Grades)
                  .HasForeignKey(e => e.ExamId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Student)
                  .WithMany(s => s.Grades)
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.EnteredByUser)
                  .WithMany()
                  .HasForeignKey(e => e.EnteredBy)
                  .OnDelete(DeleteBehavior.SetNull);

            // Check constraint for score 0-100
            entity.ToTable(t => t.HasCheckConstraint("CHK_Grades_Score", "[Score] >= 0 AND [Score] <= 100"));
        });

        // Fee configuration
        modelBuilder.Entity<Fee>(entity =>
        {
            entity.HasKey(e => e.FeeId);
            entity.Property(e => e.Period).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("Pending");

            entity.HasOne(e => e.Student)
                  .WithMany(s => s.Fees)
                  .HasForeignKey(e => e.StudentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);
            entity.Property(e => e.PaidAmount).HasPrecision(18, 2);

            entity.HasOne(e => e.Fee)
                  .WithMany(f => f.Payments)
                  .HasForeignKey(e => e.FeeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ReceivedByUser)
                  .WithMany()
                  .HasForeignKey(e => e.ReceivedBy)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.Property(e => e.PasswordHash).HasMaxLength(256).IsRequired();

            entity.HasOne(e => e.Role)
                  .WithMany(r => r.Users)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId);
            entity.Property(e => e.RoleName).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        // Permission configuration
        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId);
            entity.Property(e => e.Key).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Key).IsUnique();
        });

        // RolePermission configuration (Many-to-Many)
        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId });

            entity.HasOne(e => e.Role)
                  .WithMany(r => r.RolePermissions)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Permission)
                  .WithMany(p => p.RolePermissions)
                  .HasForeignKey(e => e.PermissionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Roles
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "Admin", Description = "Sistem Yöneticisi - Tam Yetki" },
            new Role { RoleId = 2, RoleName = "Secretary", Description = "Sekreter - Öğrenci/Veli/Ödeme İşlemleri" },
            new Role { RoleId = 3, RoleName = "Teacher", Description = "Öğretmen - Devamsızlık/Not Girişi" }
        );

        // Admin user (password: Admin123!)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                Username = "admin",
                PasswordHash = "AQAAAAIAAYagAAAAELbRp5dM4s1iGN1Jz4Ue3Q==", // Admin123! hashed
                Email = "admin@schoolautomation.com",
                FullName = "Sistem Yöneticisi",
                RoleId = 1,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1)
            }
        );

        // Sample classes
        modelBuilder.Entity<Class>().HasData(
            new Class { ClassId = 1, Name = "9-A", Grade = 9, Section = "A", Capacity = 30, IsActive = true },
            new Class { ClassId = 2, Name = "9-B", Grade = 9, Section = "B", Capacity = 30, IsActive = true },
            new Class { ClassId = 3, Name = "10-A", Grade = 10, Section = "A", Capacity = 28, IsActive = true },
            new Class { ClassId = 4, Name = "10-B", Grade = 10, Section = "B", Capacity = 28, IsActive = true },
            new Class { ClassId = 5, Name = "11-A", Grade = 11, Section = "A", Capacity = 25, IsActive = true },
            new Class { ClassId = 6, Name = "11-B", Grade = 11, Section = "B", Capacity = 25, IsActive = true },
            new Class { ClassId = 7, Name = "12-A", Grade = 12, Section = "A", Capacity = 24, IsActive = true },
            new Class { ClassId = 8, Name = "12-B", Grade = 12, Section = "B", Capacity = 24, IsActive = true }
        );

        // Sample courses
        modelBuilder.Entity<Course>().HasData(
            new Course { CourseId = 1, CourseName = "Matematik", CourseCode = "MAT", WeeklyHour = 6, IsActive = true },
            new Course { CourseId = 2, CourseName = "Fizik", CourseCode = "FIZ", WeeklyHour = 4, IsActive = true },
            new Course { CourseId = 3, CourseName = "Kimya", CourseCode = "KIM", WeeklyHour = 4, IsActive = true },
            new Course { CourseId = 4, CourseName = "Biyoloji", CourseCode = "BIY", WeeklyHour = 4, IsActive = true },
            new Course { CourseId = 5, CourseName = "Türk Dili ve Edebiyatı", CourseCode = "TDE", WeeklyHour = 5, IsActive = true },
            new Course { CourseId = 6, CourseName = "Tarih", CourseCode = "TAR", WeeklyHour = 2, IsActive = true },
            new Course { CourseId = 7, CourseName = "Coğrafya", CourseCode = "COG", WeeklyHour = 2, IsActive = true },
            new Course { CourseId = 8, CourseName = "İngilizce", CourseCode = "ING", WeeklyHour = 6, IsActive = true },
            new Course { CourseId = 9, CourseName = "Beden Eğitimi", CourseCode = "BED", WeeklyHour = 2, IsActive = true },
            new Course { CourseId = 10, CourseName = "Görsel Sanatlar", CourseCode = "GOR", WeeklyHour = 1, IsActive = true },
            new Course { CourseId = 11, CourseName = "Müzik", CourseCode = "MUZ", WeeklyHour = 1, IsActive = true }
        );

        // Permissions
        var permissions = new[]
        {
            new Permission { PermissionId = 1, Key = "Students.View", Description = "Öğrenci listesini görüntüleme", Module = "Students" },
            new Permission { PermissionId = 2, Key = "Students.Create", Description = "Yeni öğrenci ekleme", Module = "Students" },
            new Permission { PermissionId = 3, Key = "Students.Edit", Description = "Öğrenci bilgilerini düzenleme", Module = "Students" },
            new Permission { PermissionId = 4, Key = "Students.Delete", Description = "Öğrenci silme", Module = "Students" },
            new Permission { PermissionId = 5, Key = "Teachers.View", Description = "Öğretmen listesini görüntüleme", Module = "Teachers" },
            new Permission { PermissionId = 6, Key = "Teachers.Create", Description = "Yeni öğretmen ekleme", Module = "Teachers" },
            new Permission { PermissionId = 7, Key = "Teachers.Edit", Description = "Öğretmen bilgilerini düzenleme", Module = "Teachers" },
            new Permission { PermissionId = 8, Key = "Teachers.Delete", Description = "Öğretmen silme", Module = "Teachers" },
            new Permission { PermissionId = 9, Key = "Classes.View", Description = "Sınıf listesini görüntüleme", Module = "Classes" },
            new Permission { PermissionId = 10, Key = "Attendance.View", Description = "Devamsızlık listesini görüntüleme", Module = "Attendance" },
            new Permission { PermissionId = 11, Key = "Attendance.Create", Description = "Yoklama alma", Module = "Attendance" },
            new Permission { PermissionId = 12, Key = "Grades.View", Description = "Not listesini görüntüleme", Module = "Grades" },
            new Permission { PermissionId = 13, Key = "Grades.Create", Description = "Not girişi", Module = "Grades" },
            new Permission { PermissionId = 14, Key = "Fees.View", Description = "Ödeme listesini görüntüleme", Module = "Fees" },
            new Permission { PermissionId = 15, Key = "Payments.Create", Description = "Ödeme alma", Module = "Fees" },
            new Permission { PermissionId = 16, Key = "Reports.View", Description = "Raporları görüntüleme", Module = "Reports" },
            new Permission { PermissionId = 17, Key = "Settings.View", Description = "Ayarları görüntüleme", Module = "Settings" },
            new Permission { PermissionId = 18, Key = "Users.Manage", Description = "Kullanıcı yönetimi", Module = "Settings" }
        };
        modelBuilder.Entity<Permission>().HasData(permissions);

        // Admin role gets all permissions
        var adminPermissions = permissions.Select(p => new RolePermission { RoleId = 1, PermissionId = p.PermissionId }).ToArray();
        modelBuilder.Entity<RolePermission>().HasData(adminPermissions);
    }
}
