namespace SchoolAutomation.Entities.DTOs;

/// <summary>
/// Student risk assessment result DTO
/// </summary>
public class StudentRiskDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int RiskScore { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string RiskLevelColor { get; set; } = string.Empty;
    public List<RiskReasonDto> Reasons { get; set; } = new();
    
    /// <summary>
    /// Get risk level based on score
    /// </summary>
    public static (string Level, string Color) GetRiskLevel(int score)
    {
        return score switch
        {
            <= 25 => ("Düşük Risk", "#00B894"),      // Green
            <= 50 => ("Orta Risk", "#FDCB6E"),       // Yellow
            <= 75 => ("Yüksek Risk", "#E59462"),     // Orange
            _ => ("Kritik Risk", "#E17055")          // Red
        };
    }
}

/// <summary>
/// Risk reason with score contribution
/// </summary>
public class RiskReasonDto
{
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ScoreContribution { get; set; }
    public string Icon { get; set; } = "⚠️";
}

/// <summary>
/// Grade trend data point for chart
/// </summary>
public class GradeTrendDto
{
    public DateTime Date { get; set; }
    public string ExamName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public decimal ClassAverage { get; set; }
}

/// <summary>
/// Student performance summary
/// </summary>
public class StudentPerformanceSummaryDto
{
    public int TotalExams { get; set; }
    public decimal AverageScore { get; set; }
    public decimal ClassAverageScore { get; set; }
    public int TotalAbsenceDays { get; set; }
    public int Last14DaysAbsence { get; set; }
    public decimal TotalUnpaidFees { get; set; }
    public bool HasOverdueFees { get; set; }
}
