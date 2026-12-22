using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.AI.Interfaces;

/// <summary>
/// AI text generation service interface
/// </summary>
public interface IAiTextService
{
    /// <summary>
    /// Generate a parent message draft using AI
    /// </summary>
    /// <param name="request">Student data for message generation</param>
    /// <returns>Generated message with subject and body</returns>
    Task<ParentMessageResponseDto> GenerateParentMessageAsync(ParentMessageRequestDto request);

    /// <summary>
    /// Verilen talimat ve bilgilerle serbest metin üretir (öneri, karne yorumu, rapor özeti)
    /// </summary>
    Task<AiTextResultDto> GenerateTextAsync(string systemPrompt, string userPrompt);
}
