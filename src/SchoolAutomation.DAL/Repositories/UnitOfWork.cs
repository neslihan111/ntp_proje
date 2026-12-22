using Microsoft.EntityFrameworkCore.Storage;
using SchoolAutomation.DAL.Context;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.DAL.Repositories;

/// <summary>
/// Unit of Work implementation
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly SchoolDbContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    // Repositories (lazy initialization)
    private IRepository<Student>? _students;
    private IRepository<Parent>? _parents;
    private IRepository<StudentParent>? _studentParents;
    private IRepository<Teacher>? _teachers;
    private IRepository<Class>? _classes;
    private IRepository<Course>? _courses;
    private IRepository<TeacherCourse>? _teacherCourses;
    private IRepository<Schedule>? _schedules;
    private IRepository<Attendance>? _attendances;
    private IRepository<Exam>? _exams;
    private IRepository<Grade>? _grades;
    private IRepository<Fee>? _fees;
    private IRepository<Payment>? _payments;
    private IRepository<User>? _users;
    private IRepository<Role>? _roles;
    private IRepository<Permission>? _permissions;
    private IRepository<RolePermission>? _rolePermissions;

    public UnitOfWork(SchoolDbContext context)
    {
        _context = context;
    }

    public IRepository<Student> Students => _students ??= new Repository<Student>(_context);
    public IRepository<Parent> Parents => _parents ??= new Repository<Parent>(_context);
    public IRepository<StudentParent> StudentParents => _studentParents ??= new Repository<StudentParent>(_context);
    public IRepository<Teacher> Teachers => _teachers ??= new Repository<Teacher>(_context);
    public IRepository<Class> Classes => _classes ??= new Repository<Class>(_context);
    public IRepository<Course> Courses => _courses ??= new Repository<Course>(_context);
    public IRepository<TeacherCourse> TeacherCourses => _teacherCourses ??= new Repository<TeacherCourse>(_context);
    public IRepository<Schedule> Schedules => _schedules ??= new Repository<Schedule>(_context);
    public IRepository<Attendance> Attendances => _attendances ??= new Repository<Attendance>(_context);
    public IRepository<Exam> Exams => _exams ??= new Repository<Exam>(_context);
    public IRepository<Grade> Grades => _grades ??= new Repository<Grade>(_context);
    public IRepository<Fee> Fees => _fees ??= new Repository<Fee>(_context);
    public IRepository<Payment> Payments => _payments ??= new Repository<Payment>(_context);
    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<Role> Roles => _roles ??= new Repository<Role>(_context);
    public IRepository<Permission> Permissions => _permissions ??= new Repository<Permission>(_context);
    public IRepository<RolePermission> RolePermissions => _rolePermissions ??= new Repository<RolePermission>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context.Dispose();
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
