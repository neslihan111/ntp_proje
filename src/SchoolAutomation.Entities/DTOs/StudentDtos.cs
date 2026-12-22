namespace SchoolAutomation.Entities.DTOs;

/// <summary>
/// Student DTO for list views and data transfer
/// </summary>
public class StudentDto
{
    public int StudentId { get; set; }
    public string TcNo { get; set; } = string.Empty;
    public string? StudentNumber { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string FullName => $"{Name} {Surname}";
    public DateTime? BirthDate { get; set; }
    public string? Gender { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int? ClassId { get; set; }
    public string? ClassName { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime? EnrollmentDate { get; set; }
    public string? PhotoPath { get; set; }

    // Summary fields for list views
    public int AbsenceCount { get; set; }
    public decimal TotalDebt { get; set; }
    public decimal AverageGrade { get; set; }
}

/// <summary>
/// Student create/update DTO
/// </summary>
public class StudentCreateDto
{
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
}

/// <summary>
/// Student summary for quick display
/// </summary>
public class StudentSummaryDto
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? ClassName { get; set; }
    public string Status { get; set; } = string.Empty;
    public int AbsenceCount { get; set; }
    public decimal TotalDebt { get; set; }
    public bool HasDebt => TotalDebt > 0;
    public bool HighAbsence => AbsenceCount > 10;
}
