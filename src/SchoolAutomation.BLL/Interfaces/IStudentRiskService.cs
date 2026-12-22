using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.BLL.Interfaces;

/// <summary>
/// Student performance risk assessment service interface
/// </summary>
public interface IStudentRiskService
{
    /// <summary>
    /// Calculate risk score for a student based on multiple factors
    /// </summary>
    /// <param name="studentId">Student ID</param>
    /// <returns>Risk assessment result with score and reasons</returns>
    Task<StudentRiskDto> CalculateRiskAsync(int studentId);
    
    /// <summary>
    /// Get grade trend data for chart visualization
    /// </summary>
    /// <param name="studentId">Student ID</param>
    /// <param name="months">Number of months to look back</param>
    /// <returns>List of grade data points</returns>
    Task<List<GradeTrendDto>> GetGradeTrendAsync(int studentId, int months = 6);
    
    /// <summary>
    /// Get performance summary for a student
    /// </summary>
    /// <param name="studentId">Student ID</param>
    /// <returns>Performance summary data</returns>
    Task<StudentPerformanceSummaryDto> GetPerformanceSummaryAsync(int studentId);
}
