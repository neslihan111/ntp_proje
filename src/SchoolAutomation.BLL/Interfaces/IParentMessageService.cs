using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.BLL.Interfaces;

/// <summary>
/// Service for generating parent messages with AI assistance
/// </summary>
public interface IParentMessageService
{
    /// <summary>
    /// Prepare student data for message generation
    /// </summary>
    /// <param name="studentId">Student ID</param>
    /// <returns>Request DTO with student data</returns>
    Task<ParentMessageRequestDto> PrepareMessageDataAsync(int studentId);
    
    /// <summary>
    /// Generate a parent message using AI
    /// </summary>
    /// <param name="studentId">Student ID</param>
    /// <returns>Generated message with subject and body</returns>
    Task<ParentMessageResponseDto> GenerateMessageAsync(int studentId);
}
