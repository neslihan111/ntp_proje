namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Exam entity for exam/test definitions
/// </summary>
public class Exam
{
    public int ExamId { get; set; }
    public int CourseId { get; set; }
    public int ClassId { get; set; }
    public string ExamName { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public string ExamType { get; set; } = string.Empty; // Yazili, Sozlu, Performans, Proje
    public decimal MaxScore { get; set; } = 100;
    public decimal Weight { get; set; } = 1;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual Course Course { get; set; } = null!;
    public virtual Class Class { get; set; } = null!;
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
