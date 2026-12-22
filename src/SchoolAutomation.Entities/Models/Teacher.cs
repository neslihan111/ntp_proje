namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Teacher entity representing a teacher in the school
/// </summary>
public class Teacher
{
    public int TeacherId { get; set; }
    public string? TcNo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? Branch { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime? HireDate { get; set; }
    public string Status { get; set; } = "Active";
    public string? PhotoPath { get; set; }
    public int? UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual User? User { get; set; }
    public virtual ICollection<TeacherCourse> TeacherCourses { get; set; } = new List<TeacherCourse>();
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    // Computed properties
    public string FullName => $"{Name} {Surname}";
}
