namespace SmartAITutor.Models;

public class NoteDocument
{
    public int Id { get; set; }
    public string FileName { get; set; } = "";
    public string RawText { get; set; } = "";
    public string? Summary { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public List<Quiz> Quizzes { get; set; } = new();
}