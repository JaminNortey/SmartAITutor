using System.Text;
using System.Text.Json;
using SmartAITutor.Models;

namespace SmartAITutor.Services;

public class AiService : IAiService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public AiService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    private async Task<string> CallGeminiAsync(string userPrompt)
    {
        var apiKey = _config["Gemini:ApiKey"];
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={apiKey}";

        var request = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = userPrompt } } }
            }
        };

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
        };

        var response = await _http.SendAsync(httpRequest);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(body);

        return doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "";
    }

    public async Task<string> SummarizeAsync(string text)
    {
        var prompt = $"Summarize the following study notes into concise bullet points " +
                     $"highlighting the key concepts a student should remember:\n\n{text}";
        return await CallGeminiAsync(prompt);
    }

    public async Task<List<QuizQuestion>> GenerateQuizAsync(string text, int questionCount = 5)
    {
        var prompt = $$"""
            Based on the notes below, generate {{questionCount}} multiple-choice quiz questions.
            Respond ONLY with valid JSON in this exact shape, no extra text, no markdown code fences:
            [
              {
                "question": "...",
                "options": ["A", "B", "C", "D"],
                "correctAnswer": "...",
                "explanation": "..."
              }
            ]

            Notes:
            {{text}}
            """;

        var raw = await CallGeminiAsync(prompt);
        var clean = raw.Replace("```json", "").Replace("```", "").Trim();

        try
        {
            var questions = JsonSerializer.Deserialize<List<QuizQuestion>>(clean,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return questions ?? new List<QuizQuestion>();
        }
        catch (JsonException)
        {
            return new List<QuizQuestion>();
        }
    }
}