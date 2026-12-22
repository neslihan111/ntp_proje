using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.BLL.Services;

/// <summary>
/// Dashboard service implementation
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAttendanceService _attendanceService;
    private readonly IFeeService _feeService;

    public DashboardService(IUnitOfWork unitOfWork, IAttendanceService attendanceService, IFeeService feeService)
    {
        _unitOfWork = unitOfWork;
        _attendanceService = attendanceService;
        _feeService = feeService;
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var today = DateTime.Today;
        var weekEnd = today.AddDays(7);

        var totalStudents = await _unitOfWork.Students.CountAsync(s => s.Status == "Active");
        var totalTeachers = await _unitOfWork.Teachers.CountAsync(t => t.Status == "Active");
        var totalClasses = await _unitOfWork.Classes.CountAsync(c => c.IsActive);

        var todayAbsence = await _unitOfWork.Attendances.CountAsync(
            a => a.Date.Date == today && !a.IsPresent);

        var thisWeekExams = await _unitOfWork.Exams.CountAsync(
            e => e.ExamDate >= today && e.ExamDate <= weekEnd);

        var totalUnpaidFees = await _feeService.GetTotalUnpaidFeesAsync();

        var upcomingPayments = await _unitOfWork.Fees.CountAsync(
            f => f.Status != "Paid" && f.DueDate <= weekEnd);

        return new DashboardStatsDto
        {
            TotalStudents = totalStudents,
            TotalTeachers = totalTeachers,
            TotalClasses = totalClasses,
            TodayAbsenceCount = todayAbsence,
            ThisWeekExamCount = thisWeekExams,
            TotalUnpaidFees = totalUnpaidFees,
            UpcomingPaymentsCount = upcomingPayments
        };
    }

    public async Task<IEnumerable<AttendanceChartDto>> GetAttendanceChartDataAsync(int days = 7)
    {
        return await _attendanceService.GetAttendanceChartDataAsync(days);
    }

    public async Task<IEnumerable<FeeStatusChartDto>> GetFeeStatusChartDataAsync()
    {
        return await _feeService.GetFeeStatusChartDataAsync();
    }

    public async Task<IEnumerable<UpcomingExamDto>> GetUpcomingExamsAsync(int days = 7)
    {
        var today = DateTime.Today;
        var endDate = today.AddDays(days);

        return await _unitOfWork.Exams.Query()
            .Include(e => e.Course)
            .Include(e => e.Class)
            .Where(e => e.ExamDate >= today && e.ExamDate <= endDate)
            .OrderBy(e => e.ExamDate)
            .Select(e => new UpcomingExamDto
            {
                ExamId = e.ExamId,
                ExamName = e.ExamName,
                CourseName = e.Course.CourseName,
                ClassName = e.Class.Name,
                ExamDate = e.ExamDate,
                ExamType = e.ExamType
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<TodayAbsentDto>> GetTodayAbsentStudentsAsync()
    {
        return await _attendanceService.GetTodayAbsentStudentsAsync();
    }

    public async Task<IEnumerable<UpcomingPaymentDto>> GetUpcomingPaymentsAsync(int days = 7)
    {
        return await _feeService.GetUpcomingPaymentsAsync(days);
    }
}
