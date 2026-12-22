namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Attendance entity for daily attendance records
/// </summary>
public class Attendance
{
    public int AttendanceId { get; set; }
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public bool IsPresent { get; set; } = true;
    public bool IsExcused { get; set; }
    public string? Note { get; set; }
    public int? RecordedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual Student Student { get; set; } = null!;
    public virtual User? RecordedByUser { get; set; }

    // Helper properties
    public string StatusText => IsPresent ? "Var" : (IsExcused ? "İzinli" : "Yok");
}
