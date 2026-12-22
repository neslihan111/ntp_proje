namespace SchoolAutomation.Entities.DTOs;

/// <summary>
/// Dashboard statistics DTO
/// </summary>
public class DashboardStatsDto
{
    public int TotalStudents { get; set; }
    public int TotalTeachers { get; set; }
    public int TotalClasses { get; set; }
    public int TodayAbsenceCount { get; set; }
    public int ThisWeekExamCount { get; set; }
    public decimal TotalUnpaidFees { get; set; }
    public int UpcomingPaymentsCount { get; set; }
}

/// <summary>
/// Attendance statistics for charts
/// </summary>
public class AttendanceChartDto
{
    public DateTime Date { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public int ExcusedCount { get; set; }
}

/// <summary>
/// Fee status for charts
/// </summary>
public class FeeStatusChartDto
{
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Count { get; set; }
}

/// <summary>
/// Upcoming exam for dashboard
/// </summary>
public class UpcomingExamDto
{
    public int ExamId { get; set; }
    public string ExamName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public DateTime ExamDate { get; set; }
    public string ExamType { get; set; } = string.Empty;
}

/// <summary>
/// Today's absent students
/// </summary>
public class TodayAbsentDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public bool IsExcused { get; set; }
}

/// <summary>
/// Upcoming payment
/// </summary>
public class UpcomingPaymentDto
{
    public int FeeId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public decimal RemainingAmount { get; set; }
    public DateTime DueDate { get; set; }
    public int DaysUntilDue { get; set; }
}
