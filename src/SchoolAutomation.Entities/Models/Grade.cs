namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Grade entity for student exam scores
/// </summary>
public class Grade
{
    public int GradeId { get; set; }
    public int ExamId { get; set; }
    public int StudentId { get; set; }
    public decimal? Score { get; set; }
    public string? LetterGrade { get; set; }
    public string? Note { get; set; }
    public int? EnteredBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual Exam Exam { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
    public virtual User? EnteredByUser { get; set; }

    // Helper properties
    public string ScoreDisplay => Score.HasValue ? Score.Value.ToString("0.##") : "-";
}
