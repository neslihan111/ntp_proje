namespace SchoolAutomation.Entities.DTOs;

/// <summary>
/// Request DTO for parent message generation
/// </summary>
public class ParentMessageRequestDto
{
    /// <summary>
    /// Student's full name
    /// </summary>
    public string StudentName { get; set; } = string.Empty;
    
    /// <summary>
    /// Class name (e.g., "10-A")
    /// </summary>
    public string ClassName { get; set; } = string.Empty;
    
    /// <summary>
    /// Number of absences in the last 30 days
    /// </summary>
    public int AbsenceCountLast30Days { get; set; }
    
    /// <summary>
    /// Recent exam results (last 3 exams)
    /// </summary>
    public List<RecentExamDto> RecentExams { get; set; } = new();
    
    /// <summary>
    /// Outstanding debt amount (null if no debt)
    /// </summary>
    public decimal? DebtAmount { get; set; }
}

/// <summary>
/// Recent exam data for AI context
/// </summary>
public class RecentExamDto
{
    /// <summary>
    /// Course/subject name
    /// </summary>
    public string CourseName { get; set; } = string.Empty;
    
    /// <summary>
    /// Exam score (0-100)
    /// </summary>
    public decimal Score { get; set; }
    
    /// <summary>
    /// Exam date
    /// </summary>
    public DateTime ExamDate { get; set; }
    
    /// <summary>
    /// Exam type (e.g., "Yazılı", "Sözlü")
    /// </summary>
    public string ExamType { get; set; } = string.Empty;
}

/// <summary>
/// Response DTO from AI message generation
/// </summary>
public class ParentMessageResponseDto
{
    /// <summary>
    /// Email subject line
    /// </summary>
    public string Subject { get; set; } = string.Empty;
    
    /// <summary>
    /// Email body content
    /// </summary>
    public string Body { get; set; } = string.Empty;
    
    /// <summary>
    /// Whether generation was successful
    /// </summary>
    public bool Success { get; set; }
    
    /// <summary>
    /// Error message if generation failed
    /// </summary>
    public string? ErrorMessage { get; set; }
}
