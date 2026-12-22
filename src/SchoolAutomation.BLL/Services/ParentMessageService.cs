using Microsoft.EntityFrameworkCore;
using SchoolAutomation.AI.Interfaces;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.BLL.Services;

/// <summary>
/// Service for generating parent messages with AI assistance
/// </summary>
public class ParentMessageService : IParentMessageService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAiTextService _aiTextService;

    public ParentMessageService(IUnitOfWork unitOfWork, IAiTextService aiTextService)
    {
        _unitOfWork = unitOfWork;
        _aiTextService = aiTextService;
    }

    public async Task<ParentMessageRequestDto> PrepareMessageDataAsync(int studentId)
    {
        var student = await _unitOfWork.Students.Query()
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s => s.StudentId == studentId);

        if (student == null)
        {
            return new ParentMessageRequestDto
            {
                StudentName = "Bilinmiyor",
                ClassName = "Bilinmiyor"
            };
        }

        // Get absence count for last 30 days
        var thirtyDaysAgo = DateTime.Today.AddDays(-30);
        var absenceCount = await _unitOfWork.Attendances.Query()
            .Where(a => a.StudentId == studentId 
                && a.Date >= thirtyDaysAgo 
                && !a.IsPresent)
            .CountAsync();

        // Get last 3 exam results
        var recentExams = await _unitOfWork.Grades.Query()
            .Include(g => g.Exam)
                .ThenInclude(e => e.Course)
            .Where(g => g.StudentId == studentId && g.Exam != null && g.Score.HasValue)
            .OrderByDescending(g => g.Exam!.ExamDate)
            .Take(3)
            .Select(g => new RecentExamDto
            {
                CourseName = g.Exam!.Course != null ? g.Exam.Course.CourseName : "Bilinmiyor",
                Score = g.Score ?? 0,
                ExamDate = g.Exam.ExamDate,
                ExamType = g.Exam.ExamType ?? "Yazılı"
            })
            .ToListAsync();

        // Get outstanding debt - load fees and calculate
        var fees = await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .Where(f => f.StudentId == studentId && f.Status != "Paid")
            .ToListAsync();
        var outstandingDebt = fees.Sum(f => f.RemainingAmount);

        return new ParentMessageRequestDto
        {
            StudentName = student.FullName,
            ClassName = student.Class?.Name ?? "Sınıf Atanmamış",
            AbsenceCountLast30Days = absenceCount,
            RecentExams = recentExams,
            DebtAmount = outstandingDebt > 0 ? outstandingDebt : null
        };
    }

    public async Task<ParentMessageResponseDto> GenerateMessageAsync(int studentId)
    {
        var requestData = await PrepareMessageDataAsync(studentId);
        return await _aiTextService.GenerateParentMessageAsync(requestData);
    }
}
