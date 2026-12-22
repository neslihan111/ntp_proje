using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.DAL.Repositories;

/// <summary>
/// Unit of Work interface for managing transactions
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<Student> Students { get; }
    IRepository<Parent> Parents { get; }
    IRepository<StudentParent> StudentParents { get; }
    IRepository<Teacher> Teachers { get; }
    IRepository<Class> Classes { get; }
    IRepository<Course> Courses { get; }
    IRepository<TeacherCourse> TeacherCourses { get; }
    IRepository<Schedule> Schedules { get; }
    IRepository<Attendance> Attendances { get; }
    IRepository<Exam> Exams { get; }
    IRepository<Grade> Grades { get; }
    IRepository<Fee> Fees { get; }
    IRepository<Payment> Payments { get; }
    IRepository<User> Users { get; }
    IRepository<Role> Roles { get; }
    IRepository<Permission> Permissions { get; }
    IRepository<RolePermission> RolePermissions { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
