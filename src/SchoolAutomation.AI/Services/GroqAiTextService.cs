using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using SchoolAutomation.AI.Configuration;
using SchoolAutomation.AI.Interfaces;
using SchoolAutomation.Entities.DTOs;

namespace SchoolAutomation.AI.Services;

/// <summary>
/// Groq AI text generation service implementation (OpenAI-compatible API)
/// </summary>
public class GroqAiTextService : IAiTextService
{
    private readonly HttpClient _httpClient;
    private readonly AiSettings _settings;

    public GroqAiTextService(HttpClient httpClient, IOptions<AiSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
    }

    public async Task<ParentMessageResponseDto> GenerateParentMessageAsync(ParentMessageRequestDto request)
    {
        var result = await GenerateTextAsync(
            "Sen bir okul yönetim sistemi asistanısın. Velilere gönderilecek resmi, nazik ve profesyonel Türkçe mesajlar oluşturuyorsun.",
            BuildPrompt(request));

        if (!result.Success)
        {
            return new ParentMessageResponseDto { Success = false, ErrorMessage = result.ErrorMessage };
        }

        // Parse the response to extract subject and body
        return ParseAiResponse(result.Text);
    }

    public async Task<AiTextResultDto> GenerateTextAsync(string systemPrompt, string userPrompt)
    {
        if (string.IsNullOrWhiteSpace(_settings.GroqApiKey))
        {
            return AiTextResultDto.Fail("API anahtarı yapılandırılmamış. Lütfen appsettings.json dosyasında GroqApiKey değerini ayarlayın.");
        }

        try
        {
            var requestBody = new GroqRequest
            {
                Model = _settings.GroqModel,
                Messages = new[]
                {
                    new GroqMessage { Role = "system", Content = systemPrompt },
                    new GroqMessage { Role = "user", Content = userPrompt }
                },
                Temperature = 0.7,
                MaxTokens = 3000 // Modelin düşünme adımı da bu sınıra dahildir
            };

            var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, _settings.GroqApiUrl);
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.GroqApiKey);
            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(httpRequest);
            var responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return AiTextResultDto.Fail($"API hatası ({response.StatusCode}): {responseJson}");
            }

            var groqResponse = JsonSerializer.Deserialize<GroqResponse>(responseJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Ekranda düz metin gösterildiği için kalın yazı işaretlerini temizle
            var text = groqResponse?.Choices?.FirstOrDefault()?.Message?.Content?.Replace("**", "").Trim();

            return string.IsNullOrWhiteSpace(text)
                ? AiTextResultDto.Fail("AI yanıtı boş döndü.")
                : AiTextResultDto.Ok(text);
        }
        catch (HttpRequestException ex)
        {
            return AiTextResultDto.Fail($"Ağ hatası: {ex.Message}");
        }
        catch (Exception ex)
        {
            return AiTextResultDto.Fail($"Beklenmeyen hata: {ex.Message}");
        }
    }

    private string BuildPrompt(ParentMessageRequestDto request)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Aşağıdaki öğrenci bilgilerine dayanarak veliye gönderilecek bir mesaj taslağı oluştur:");
        sb.AppendLine();
        sb.AppendLine($"Öğrenci Adı: {request.StudentName}");
        sb.AppendLine($"Sınıf: {request.ClassName}");
        sb.AppendLine($"Son 30 Gündeki Devamsızlık: {request.AbsenceCountLast30Days} gün");

        if (request.RecentExams.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Son Sınav Notları:");
            foreach (var exam in request.RecentExams)
            {
                sb.AppendLine($"  - {exam.CourseName} ({exam.ExamType}): {exam.Score:F0} puan ({exam.ExamDate:dd.MM.yyyy})");
            }
        }
        else
        {
            sb.AppendLine("Son Sınav Notları: Henüz sınav kaydı yok");
        }

        if (request.DebtAmount.HasValue && request.DebtAmount.Value > 0)
        {
            sb.AppendLine($"Borç Durumu: {request.DebtAmount.Value:N2} TL ödenmemiş borç var");
        }
        else
        {
            sb.AppendLine("Borç Durumu: Borç yok");
        }

        sb.AppendLine();
        sb.AppendLine("Kurallar:");
        sb.AppendLine("1. Mesaj resmi ve kurumsal olmalı");
        sb.AppendLine("2. Hitap 'Sayın Veli' şeklinde olmalı");
        sb.AppendLine("3. Öğrencinin durumunu özetlemeli");
        sb.AppendLine("4. Devamsızlık veya düşük not varsa nazikçe uyarmalı");
        sb.AppendLine("5. Borç varsa ödeme hatırlatması yapmalı");
        sb.AppendLine("6. Olumlu bir dil kullanmalı ve işbirliği çağrısı yapmalı");
        sb.AppendLine("7. Mesaj en fazla 200 kelime olmalı");
        sb.AppendLine();
        sb.AppendLine("Yanıtını aşağıdaki formatta ver:");
        sb.AppendLine("KONU: [kısa konu başlığı]");
        sb.AppendLine("MESAJ:");
        sb.AppendLine("[mesaj içeriği]");

        return sb.ToString();
    }

    private ParentMessageResponseDto ParseAiResponse(string response)
    {
        var result = new ParentMessageResponseDto { Success = true };

        // Try to parse KONU: and MESAJ: format
        var lines = response.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var subject = "";
        var bodyStartIndex = -1;

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (line.StartsWith("KONU:", StringComparison.OrdinalIgnoreCase))
            {
                subject = line.Substring(5).Trim();
            }
            else if (line.StartsWith("MESAJ:", StringComparison.OrdinalIgnoreCase))
            {
                bodyStartIndex = i;
                // Check if there's content on the same line
                var sameLine = line.Substring(6).Trim();
                if (!string.IsNullOrEmpty(sameLine))
                {
                    result.Body = sameLine;
                }
                break;
            }
        }

        if (bodyStartIndex >= 0 && string.IsNullOrEmpty(result.Body))
        {
            // Get all lines after MESAJ:
            var bodyLines = lines.Skip(bodyStartIndex + 1).ToList();
            result.Body = string.Join(Environment.NewLine, bodyLines).Trim();
        }

        if (string.IsNullOrEmpty(subject))
        {
            // Fallback subject
            subject = "Öğrenci Durum Bilgilendirmesi";
        }

        if (string.IsNullOrEmpty(result.Body))
        {
            // If parsing failed, use the entire response as body
            result.Body = response.Trim();
        }

        result.Subject = subject;
        return result;
    }

    #region Groq API Models

    private class GroqRequest
    {
        public string Model { get; set; } = string.Empty;
        public GroqMessage[] Messages { get; set; } = Array.Empty<GroqMessage>();
        public double Temperature { get; set; } = 0.7;
        public int MaxTokens { get; set; } = 1024;
    }

    private class GroqMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    private class GroqResponse
    {
        public GroqChoice[]? Choices { get; set; }
    }

    private class GroqChoice
    {
        public GroqMessageResponse? Message { get; set; }
    }

    private class GroqMessageResponse
    {
        public string? Content { get; set; }
    }

    #endregion
}
