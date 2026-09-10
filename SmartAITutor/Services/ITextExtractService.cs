namespace SmartAITutor.Services;

public interface ITextExtractionService
{
    Task<string> ExtractTextAsync(Stream fileStream, string fileName);
}