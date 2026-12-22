namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Student entity representing a student in the school
/// </summary>
public class Student
{
    public int StudentId { get; set; }
    public string TcNo { get; set; } = string.Empty;
    public string? StudentNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string? Gender { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int? ClassId { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime? EnrollmentDate { get; set; }
    public string? PhotoPath { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual Class? Class { get; set; }
    public virtual ICollection<StudentParent> StudentParents { get; set; } = new List<StudentParent>();
    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
    public virtual ICollection<Fee> Fees { get; set; } = new List<Fee>();

    // Computed properties
    public string FullName => $"{Name} {Surname}";
}
