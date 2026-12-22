namespace SchoolAutomation.Entities.Models;

/// <summary>
/// TeacherCourse entity for many-to-many relationship between teachers and courses
/// </summary>
public class TeacherCourse
{
    public int TeacherCourseId { get; set; }
    public int TeacherId { get; set; }
    public int CourseId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public virtual Teacher Teacher { get; set; } = null!;
    public virtual Course Course { get; set; } = null!;
}
