using SchoolAutomation.Entities.DTOs;
using SchoolAutomation.Entities.Models;

namespace SchoolAutomation.BLL.Interfaces;

/// <summary>
/// Attendance service interface
/// </summary>
public interface IAttendanceService
{
    Task<IEnumerable<Attendance>> GetAttendanceByDateAsync(DateTime date);
    Task<IEnumerable<Attendance>> GetAttendanceByStudentAsync(int studentId, DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<Attendance>> GetAttendanceByClassAsync(int classId, DateTime date);
    Task<IEnumerable<AttendanceEntryDto>> GetAttendanceByClassAsync(int classId, DateTime date, bool asDto);
    Task<(bool Success, string Message)> SaveAttendanceAsync(int classId, DateTime date, IEnumerable<AttendanceEntryDto> entries);
    Task<(bool Success, string Message)> CreateAttendanceAsync(AttendanceCreateDto dto, int? recordedBy = null);
    Task<(bool Success, string Message)> CreateBulkAttendanceAsync(IEnumerable<AttendanceCreateDto> dtos, int? recordedBy = null);
    Task<(bool Success, string Message)> UpdateAttendanceAsync(int id, AttendanceCreateDto dto);
    Task<int> GetAbsenceCountByStudentAsync(int studentId, DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<TodayAbsentDto>> GetTodayAbsentStudentsAsync();
    Task<IEnumerable<AttendanceChartDto>> GetAttendanceChartDataAsync(int days = 7);
}
