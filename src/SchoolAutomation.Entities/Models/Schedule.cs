namespace SchoolAutomation.Entities.Models;

/// <summary>
/// Schedule entity for weekly class schedule
/// </summary>
public class Schedule
{
    public int ScheduleId { get; set; }
    public int ClassId { get; set; }
    public int CourseId { get; set; }
    public int TeacherId { get; set; }
    public int DayOfWeek { get; set; } // 1=Pazartesi, 2=Salı, ...
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string? Classroom { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public virtual Class Class { get; set; } = null!;
    public virtual Course Course { get; set; } = null!;
    public virtual Teacher Teacher { get; set; } = null!;

    // Helper properties
    public string DayName => DayOfWeek switch
    {
        1 => "Pazartesi",
        2 => "Salı",
        3 => "Çarşamba",
        4 => "Perşembe",
        5 => "Cuma",
        6 => "Cumartesi",
        7 => "Pazar",
        _ => "Bilinmiyor"
    };
}
