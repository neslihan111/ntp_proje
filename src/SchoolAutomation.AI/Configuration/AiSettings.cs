namespace SchoolAutomation.AI.Configuration;

/// <summary>
/// AI service configuration settings
/// </summary>
public class AiSettings
{
    /// <summary>
    /// Groq API key
    /// </summary>
    public string GroqApiKey { get; set; } = string.Empty;
    
    /// <summary>
    /// Groq model to use (default: llama-3.3-70b-versatile)
    /// </summary>
    public string GroqModel { get; set; } = "llama-3.3-70b-versatile";
    
    /// <summary>
    /// API base URL
    /// </summary>
    public string GroqApiUrl { get; set; } = "https://api.groq.com/openai/v1/chat/completions";
}
