using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.BLL.Interfaces;

/// <summary>
/// Yapay zekâ destekli öneri, karne yorumu ve rapor özeti servisi
/// </summary>
public interface IAiInsightService
{
    /// <summary>Risk sonucuna göre öğretmene öneri yazar</summary>
    Task<AiTextResultDto> GetTeacherAdviceAsync(int studentId);

    /// <summary>Öğrenci için dönem sonu karne yorumu yazar</summary>
    Task<AiTextResultDto> GetReportCardCommentAsync(int studentId);

    /// <summary>Rapor satırlarını sınıf bazında toplayıp kısa bir özet yazar</summary>
    Task<AiTextResultDto> SummarizeReportAsync(string reportTitle, IReadOnlyList<Dictionary<string, object?>> rows);
}
