using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.BLL.Interfaces;

/// <summary>
/// Dashboard service interface
/// </summary>
public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync();
    Task<IEnumerable<AttendanceChartDto>> GetAttendanceChartDataAsync(int days = 7);
    Task<IEnumerable<FeeStatusChartDto>> GetFeeStatusChartDataAsync();
    Task<IEnumerable<UpcomingExamDto>> GetUpcomingExamsAsync(int days = 7);
    Task<IEnumerable<TodayAbsentDto>> GetTodayAbsentStudentsAsync();
    Task<IEnumerable<UpcomingPaymentDto>> GetUpcomingPaymentsAsync(int days = 7);
}
