using SmartAITutor.Models;

namespace SmartAITutor.Services;

public interface IAiService
{
    Task<string> SummarizeAsync(string text);
    Task<List<QuizQuestion>> GenerateQuizAsync(string text, int questionCount = 5);
}