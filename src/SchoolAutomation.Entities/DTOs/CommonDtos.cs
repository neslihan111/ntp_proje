namespace SchoolAutomation.Entities.DTOs;

/// <summary>
/// Login request DTO
/// </summary>
public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Login result DTO
/// </summary>
public class LoginResultDto
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public UserDto? User { get; set; }
}

/// <summary>
/// User DTO
/// </summary>
public class UserDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? FullName { get; set; }
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = new();
}

/// <summary>
/// Attendance create DTO
/// </summary>
public class AttendanceCreateDto
{
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public bool IsPresent { get; set; }
    public bool IsExcused { get; set; }
    public string? Note { get; set; }
}

/// <summary>
/// Attendance entry DTO for grid editing
/// </summary>
public class AttendanceEntryDto
{
    public int AttendanceId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public bool IsPresent { get; set; } = true;
    public bool IsExcused { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Fee create DTO
/// </summary>
public class FeeCreateDto
{
    public int StudentId { get; set; }
    public string Period { get; set; } = string.Empty;
    public string? FeeType { get; set; }
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// Payment create DTO
/// </summary>
public class PaymentCreateDto
{
    public int FeeId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.Now;
    public string? PaymentMethod { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
}
