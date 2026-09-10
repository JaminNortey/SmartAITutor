namespace SmartAITutor.Models;

public class Quiz
{
    public int Id { get; set; }
    public int NoteDocumentId { get; set; }
    public NoteDocument? NoteDocument { get; set; }
    public List<QuizQuestion> Questions { get; set; } = new();
}