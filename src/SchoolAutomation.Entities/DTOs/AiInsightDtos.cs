namespace SchoolAutomation.Entities.DTOs;

/// <summary>
/// Yapay zekâdan dönen serbest metin sonucu
/// </summary>
public class AiTextResultDto
{
    public bool Success { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }

    public static AiTextResultDto Ok(string text) => new() { Success = true, Text = text };
    public static AiTextResultDto Fail(string message) => new() { Success = false, ErrorMessage = message };
}
