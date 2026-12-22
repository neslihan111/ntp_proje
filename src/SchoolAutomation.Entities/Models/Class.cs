namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Class entity representing a classroom/section
/// </summary>
public class Class
{
    public int ClassId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Grade { get; set; }
    public string? Section { get; set; }
    public int Capacity { get; set; } = 30;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    // Computed properties
    public int StudentCount => Students?.Count ?? 0;
    public bool IsFull => StudentCount >= Capacity;
}
