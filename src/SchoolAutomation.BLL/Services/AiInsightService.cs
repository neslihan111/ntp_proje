using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SchoolAutomation.AI.Interfaces;
using SchoolAutomation.BLL.Interfaces;
using SchoolAutomation.DAL.Repositories;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.BLL.Services;

/// <summary>
/// Sayıları program hesaplar, yapay zekâ yalnızca metne döker.
/// Kişisel veri koruması için öğrenci adı, TC ve telefon yapay zekâya gönderilmez.
/// </summary>
public class AiInsightService : IAiInsightService
{
    private const string SystemPrompt =
        "Sen deneyimli bir okul rehberlik asistanısın. Türkçe, resmi ve yapıcı yazarsın. " +
        "Yalnızca verilen bilgileri kullanırsın, bilgi uydurmazsın, teşhis koymazsın. Düz metin yazarsın, tablo ve başlık işareti kullanmazsın.";

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly IUnitOfWork _unitOfWork;
    private readonly IStudentRiskService _riskService;
    private readonly IAiTextService _aiTextService;

    public AiInsightService(IUnitOfWork unitOfWork, IStudentRiskService riskService, IAiTextService aiTextService)
    {
        _unitOfWork = unitOfWork;
        _riskService = riskService;
        _aiTextService = aiTextService;
    }

    public async Task<AiTextResultDto> GetTeacherAdviceAsync(int studentId)
    {
        var risk = await _riskService.CalculateRiskAsync(studentId);
        var summary = await _riskService.GetPerformanceSummaryAsync(studentId);
        var trend = await _riskService.GetGradeTrendAsync(studentId);

        var sb = new StringBuilder();
        sb.AppendLine("Aşağıdaki öğrenci durumu için öğretmene uygulanabilir öneriler yaz:");
        sb.AppendLine($"Risk seviyesi: {risk.RiskLevel}");
        // Ödeme bilgisi öğretmeni ilgilendirmediği için gönderilmez
        foreach (var reason in risk.Reasons.Where(r => r.Code != "OVERDUE_FEES"))
            sb.AppendLine($"Tespit: {reason.Description}");
        sb.AppendLine($"Not ortalaması: {Format(summary.AverageScore)}, sınıf ortalaması: {Format(summary.ClassAverageScore)}");
        sb.AppendLine($"Son 14 günde devamsızlık: {summary.Last14DaysAbsence} gün");
        foreach (var exam in trend.TakeLast(5))
            sb.AppendLine($"Sınav: {exam.CourseName} {exam.Date:dd.MM.yyyy} - {Format(exam.Score)} (sınıf ort. {Format(exam.ClassAverage)})");
        sb.AppendLine();
        sb.AppendLine("Önce durumu 1-2 cümleyle özetle, sonra 4 maddelik numaralı öneri listesi ver. En fazla 150 kelime. Öğrenciden 'öğrenci' diye bahset.");

        return await _aiTextService.GenerateTextAsync(SystemPrompt, sb.ToString());
    }

    public async Task<AiTextResultDto> GetReportCardCommentAsync(int studentId)
    {
        var grades = await _unitOfWork.Grades.Query()
            .Include(g => g.Exam)
                .ThenInclude(e => e.Course)
            .Where(g => g.StudentId == studentId && g.Score.HasValue)
            .ToListAsync();

        if (grades.Count == 0)
            return AiTextResultDto.Fail("Karne yorumu için öğrencinin en az bir sınav notu olmalı.");

        var summary = await _riskService.GetPerformanceSummaryAsync(studentId);

        var sb = new StringBuilder();
        sb.AppendLine("Aşağıdaki bilgilere göre dönem sonu karnesine yazılacak öğretmen yorumunu yaz:");
        foreach (var course in grades.GroupBy(g => g.Exam.Course?.CourseName ?? "Ders").OrderBy(g => g.Key))
            sb.AppendLine($"{course.Key} ortalaması: {Format(course.Average(g => g.Score ?? 0))}");
        sb.AppendLine($"Genel ortalama: {Format(summary.AverageScore)}, sınıf ortalaması: {Format(summary.ClassAverageScore)}");
        sb.AppendLine($"Toplam devamsızlık: {summary.TotalAbsenceDays} gün");
        sb.AppendLine();
        sb.AppendLine("Güçlü yönü önce söyle, gelişmesi gereken yönü nazikçe belirt, teşvik edici bitir. 3-4 cümle, en fazla 80 kelime. 'Öğrencimiz' diye başla, puanları sayı olarak yazma.");

        return await _aiTextService.GenerateTextAsync(SystemPrompt, sb.ToString());
    }

    public async Task<AiTextResultDto> SummarizeReportAsync(string reportTitle, IReadOnlyList<Dictionary<string, object?>> rows)
    {
        if (rows.Count == 0)
            return AiTextResultDto.Fail("Özetlenecek kayıt yok. Önce raporu oluşturun.");

        var sb = new StringBuilder();
        sb.AppendLine($"'{reportTitle}' raporunu okul müdürü için özetle. Sınıf bazında hesaplanmış değerler:");
        AppendGroup(sb, "TÜM OKUL", rows);
        foreach (var group in rows.GroupBy(r => r.GetValueOrDefault("Sınıf")?.ToString() ?? "Sınıfsız").OrderBy(g => g.Key))
            AppendGroup(sb, group.Key, group.ToList());
        sb.AppendLine();
        sb.AppendLine("Genel durumu, öne çıkan 2-3 noktayı ve bir öneriyi yaz. En fazla 120 kelime. Yalnızca yukarıdaki sayıları kullan, yeni hesap yapma.");

        return await _aiTextService.GenerateTextAsync(SystemPrompt, sb.ToString());
    }

    /// <summary>
    /// Bir gruptaki sayısal sütunların toplam ve ortalamasını, durum sütununun dağılımını yazar
    /// </summary>
    private static void AppendGroup(StringBuilder sb, string name, IReadOnlyList<Dictionary<string, object?>> rows)
    {
        var parts = new List<string> { $"kayıt sayısı {rows.Count}" };

        foreach (var column in rows[0].Keys)
        {
            var values = rows.Select(r => r[column]).ToList();

            if (column == "Durum")
            {
                parts.AddRange(values.GroupBy(v => v?.ToString() ?? "-").Select(g => $"{StatusText(g.Key)} {g.Count()}"));
                continue;
            }

            var numbers = values.Where(v => v is int or long or decimal or double).Select(Convert.ToDecimal).ToList();
            if (numbers.Count == 0) continue;

            // Ortalama ve doluluk değerlerinin toplamı anlamsızdır
            parts.Add(column is "Ortalama" or "Doluluk"
                ? $"{column} (ort.) {Format(numbers.Average())}"
                : $"{column} toplam {Format(numbers.Sum())}, en yüksek {Format(numbers.Max())}");
        }

        sb.AppendLine($"{name}: {string.Join("; ", parts)}");
    }

    private static string StatusText(string status) => status switch
    {
        "Active" => "aktif",
        "Inactive" => "pasif",
        "Graduated" => "mezun",
        "Transferred" => "nakil",
        _ => status
    };

    private static string Format(decimal value) => value.ToString("#,##0.#", Tr);
}
