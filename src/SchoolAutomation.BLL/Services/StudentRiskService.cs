using Microsoft.EntityFrameworkCore;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.BLL.Services;

/// <summary>
/// Rule-based student performance risk assessment service
/// No ML - uses simple scoring rules
/// </summary>
public class StudentRiskService : IStudentRiskService
{
    private readonly IUnitOfWork _unitOfWork;

    // Risk score weights
    private const int SCORE_DECLINING_TREND = 40;
    private const int SCORE_HIGH_ABSENCE = 30;
    private const int SCORE_BELOW_AVERAGE = 20;
    private const int SCORE_OVERDUE_FEES = 10;

    public StudentRiskService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<StudentRiskDto> CalculateRiskAsync(int studentId)
    {
        var student = await _unitOfWork.Students.Query()
            .FirstOrDefaultAsync(s => s.StudentId == studentId);

        if (student == null)
        {
            return new StudentRiskDto
            {
                StudentId = studentId,
                RiskScore = 0,
                RiskLevel = "Bilinmiyor",
                RiskLevelColor = "#636E72"
            };
        }

        var reasons = new List<RiskReasonDto>();
        int totalScore = 0;

        // Factor 1: Exam grade trend (last 3 exams declining = +40)
        var trendScore = await CalculateGradeTrendScoreAsync(studentId);
        if (trendScore > 0)
        {
            totalScore += trendScore;
            reasons.Add(new RiskReasonDto
            {
                Code = "DECLINING_TREND",
                Description = "Son sınavlarda not düşüşü var",
                ScoreContribution = trendScore,
                Icon = "📉"
            });
        }

        // Factor 2: High absence in last 14 days (3+ days = +30)
        var absenceScore = await CalculateAbsenceScoreAsync(studentId);
        if (absenceScore > 0)
        {
            var absenceDays = await GetLast14DaysAbsenceCountAsync(studentId);
            totalScore += absenceScore;
            reasons.Add(new RiskReasonDto
            {
                Code = "HIGH_ABSENCE",
                Description = $"Son 14 günde {absenceDays} gün devamsızlık",
                ScoreContribution = absenceScore,
                Icon = "🚫"
            });
        }

        // Factor 3: Below class average (+20)
        var averageScore = await CalculateBelowAverageScoreAsync(studentId);
        if (averageScore > 0)
        {
            totalScore += averageScore;
            reasons.Add(new RiskReasonDto
            {
                Code = "BELOW_AVERAGE",
                Description = "Sınıf ortalamasının altında",
                ScoreContribution = averageScore,
                Icon = "📊"
            });
        }

        // Factor 4: Overdue fees (+10)
        var feeScore = await CalculateOverdueFeeScoreAsync(studentId);
        if (feeScore > 0)
        {
            totalScore += feeScore;
            reasons.Add(new RiskReasonDto
            {
                Code = "OVERDUE_FEES",
                Description = "Vadesi geçmiş ödeme mevcut",
                ScoreContribution = feeScore,
                Icon = "💰"
            });
        }

        // Cap at 100
        totalScore = Math.Min(totalScore, 100);

        var (level, color) = StudentRiskDto.GetRiskLevel(totalScore);

        // Add positive message if no risks
        if (reasons.Count == 0)
        {
            reasons.Add(new RiskReasonDto
            {
                Code = "NO_RISK",
                Description = "Herhangi bir risk faktörü tespit edilmedi",
                ScoreContribution = 0,
                Icon = "✅"
            });
        }

        return new StudentRiskDto
        {
            StudentId = studentId,
            StudentName = student.FullName,
            RiskScore = totalScore,
            RiskLevel = level,
            RiskLevelColor = color,
            Reasons = reasons.OrderByDescending(r => r.ScoreContribution).Take(3).ToList()
        };
    }

    public async Task<List<GradeTrendDto>> GetGradeTrendAsync(int studentId, int months = 6)
    {
        var startDate = DateTime.Now.AddMonths(-months);

        var grades = await _unitOfWork.Grades.Query()
            .Include(g => g.Exam)
                .ThenInclude(e => e.Course)
            .Include(g => g.Exam)
                .ThenInclude(e => e.Class)
            .Where(g => g.StudentId == studentId && 
                       g.Score.HasValue && 
                       g.Exam.ExamDate >= startDate)
            .OrderBy(g => g.Exam.ExamDate)
            .ToListAsync();

        var result = new List<GradeTrendDto>();

        foreach (var grade in grades)
        {
            // Calculate class average for this exam
            var classAvg = await _unitOfWork.Grades.Query()
                .Where(g => g.ExamId == grade.ExamId && g.Score.HasValue)
                .AverageAsync(g => g.Score ?? 0);

            result.Add(new GradeTrendDto
            {
                Date = grade.Exam.ExamDate,
                ExamName = grade.Exam.ExamName,
                CourseName = grade.Exam.Course?.CourseName ?? "",
                Score = grade.Score ?? 0,
                ClassAverage = (decimal)classAvg
            });
        }

        return result;
    }

    public async Task<StudentPerformanceSummaryDto> GetPerformanceSummaryAsync(int studentId)
    {
        var student = await _unitOfWork.Students.Query()
            .FirstOrDefaultAsync(s => s.StudentId == studentId);

        if (student == null)
        {
            return new StudentPerformanceSummaryDto();
        }

        // Get student's grades
        var grades = await _unitOfWork.Grades.Query()
            .Where(g => g.StudentId == studentId && g.Score.HasValue)
            .ToListAsync();

        // Get class average if student has a class
        decimal classAvg = 0;
        if (student.ClassId.HasValue)
        {
            var classStudentIds = await _unitOfWork.Students.Query()
                .Where(s => s.ClassId == student.ClassId)
                .Select(s => s.StudentId)
                .ToListAsync();

            classAvg = await _unitOfWork.Grades.Query()
                .Where(g => classStudentIds.Contains(g.StudentId) && g.Score.HasValue)
                .AverageAsync(g => (decimal?)g.Score) ?? 0;
        }

        // Get absence days (IsPresent = false means absent)
        var totalAbsence = await _unitOfWork.Attendances.Query()
            .CountAsync(a => a.StudentId == studentId && !a.IsPresent);

        var last14Days = DateTime.Today.AddDays(-14);
        var recentAbsence = await _unitOfWork.Attendances.Query()
            .CountAsync(a => a.StudentId == studentId && 
                            !a.IsPresent && 
                            a.Date >= last14Days);

        // Get unpaid fees using RemainingAmount computed property
        var fees = await _unitOfWork.Fees.Query()
            .Include(f => f.Payments)
            .Where(f => f.StudentId == studentId && f.Status != "Paid")
            .ToListAsync();
        
        var unpaidFees = fees.Sum(f => f.RemainingAmount);
        var hasOverdue = fees.Any(f => f.DueDate < DateTime.Today);

        return new StudentPerformanceSummaryDto
        {
            TotalExams = grades.Count,
            AverageScore = grades.Any() ? grades.Average(g => g.Score ?? 0) : 0,
            ClassAverageScore = classAvg,
            TotalAbsenceDays = totalAbsence,
            Last14DaysAbsence = recentAbsence,
            TotalUnpaidFees = unpaidFees,
            HasOverdueFees = hasOverdue
        };
    }

    #region Private Score Calculation Methods

    private async Task<int> CalculateGradeTrendScoreAsync(int studentId)
    {
        // Get last 3 exams with grades
        var recentGrades = await _unitOfWork.Grades.Query()
            .Include(g => g.Exam)
            .Where(g => g.StudentId == studentId && g.Score.HasValue)
            .OrderByDescending(g => g.Exam.ExamDate)
            .Take(3)
            .ToListAsync();

        if (recentGrades.Count < 3)
            return 0;

        // Check if there's a declining trend (each score lower than previous)
        var scores = recentGrades.Select(g => g.Score ?? 0).ToList();
        
        // Latest first, so if [0] < [1] < [2], it's declining
        if (scores[0] < scores[1] && scores[1] < scores[2])
        {
            return SCORE_DECLINING_TREND;
        }

        // Partial decline (2 out of 3)
        if (scores[0] < scores[2] && scores[2] > 0)
        {
            var decline = (scores[2] - scores[0]) / scores[2] * 100;
            if (decline > 15) // More than 15% decline
                return SCORE_DECLINING_TREND / 2; // Half points
        }

        return 0;
    }

    private async Task<int> CalculateAbsenceScoreAsync(int studentId)
    {
        var absenceDays = await GetLast14DaysAbsenceCountAsync(studentId);

        if (absenceDays >= 5)
            return SCORE_HIGH_ABSENCE;
        if (absenceDays >= 3)
            return SCORE_HIGH_ABSENCE * 2 / 3; // 20 points for 3-4 days
        if (absenceDays >= 2)
            return SCORE_HIGH_ABSENCE / 3; // 10 points for 2 days

        return 0;
    }

    private async Task<int> GetLast14DaysAbsenceCountAsync(int studentId)
    {
        var startDate = DateTime.Today.AddDays(-14);
        // IsPresent = false means absent
        return await _unitOfWork.Attendances.Query()
            .CountAsync(a => a.StudentId == studentId && 
                            !a.IsPresent && 
                            a.Date >= startDate);
    }

    private async Task<int> CalculateBelowAverageScoreAsync(int studentId)
    {
        var student = await _unitOfWork.Students.Query()
            .FirstOrDefaultAsync(s => s.StudentId == studentId);

        if (student?.ClassId == null)
            return 0;

        // Get student average
        var studentAvg = await _unitOfWork.Grades.Query()
            .Where(g => g.StudentId == studentId && g.Score.HasValue)
            .AverageAsync(g => (decimal?)g.Score);

        if (!studentAvg.HasValue)
            return 0;

        // Get class average
        var classStudentIds = await _unitOfWork.Students.Query()
            .Where(s => s.ClassId == student.ClassId)
            .Select(s => s.StudentId)
            .ToListAsync();

        var classAvg = await _unitOfWork.Grades.Query()
            .Where(g => classStudentIds.Contains(g.StudentId) && g.Score.HasValue)
            .AverageAsync(g => (decimal?)g.Score);

        if (!classAvg.HasValue)
            return 0;

        // Calculate difference
        var difference = classAvg.Value - studentAvg.Value;

        if (difference > 15) // More than 15 points below
            return SCORE_BELOW_AVERAGE;
        if (difference > 10) // 10-15 points below
            return SCORE_BELOW_AVERAGE * 2 / 3;
        if (difference > 5) // 5-10 points below
            return SCORE_BELOW_AVERAGE / 3;

        return 0;
    }

    private async Task<int> CalculateOverdueFeeScoreAsync(int studentId)
    {
        var hasOverdue = await _unitOfWork.Fees.Query()
            .AnyAsync(f => f.StudentId == studentId && 
                          f.Status != "Paid" && 
                          f.DueDate < DateTime.Today);

        return hasOverdue ? SCORE_OVERDUE_FEES : 0;
    }

    #endregion
}
