using Microsoft.EntityFrameworkCore;
using SmartAITutor.Data;
using SmartAITutor.Models;

namespace SmartAITutor.Services;

public class NotesService
{
    private readonly AppDbContext _db;
    private readonly ITextExtractionService _extractor;
    private readonly IAiService _ai;

    public NotesService(AppDbContext db, ITextExtractionService extractor, IAiService ai)
    {
        _db = db;
        _extractor = extractor;
        _ai = ai;
    }

    public async Task<NoteDocument> UploadAndProcessAsync(Stream fileStream, string fileName)
    {
        var text = await _extractor.ExtractTextAsync(fileStream, fileName);
        var summary = await _ai.SummarizeAsync(text);

        var note = new NoteDocument
        {
            FileName = fileName,
            RawText = text,
            Summary = summary
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();
        return note;
    }

    public async Task<Quiz> GenerateQuizForNoteAsync(int noteId, int questionCount = 5)
    {
        var note = await _db.Notes.FindAsync(noteId)
            ?? throw new InvalidOperationException("Note not found");

        var questions = await _ai.GenerateQuizAsync(note.RawText, questionCount);

        var quiz = new Quiz { NoteDocumentId = noteId, Questions = questions };
        _db.Quizzes.Add(quiz);
        await _db.SaveChangesAsync();
        return quiz;
    }

    public Task<List<NoteDocument>> GetAllAsync() =>
        _db.Notes.OrderByDescending(n => n.UploadedAt).ToListAsync();

    public Task<NoteDocument?> GetByIdAsync(int id) =>
        _db.Notes.Include(n => n.Quizzes).ThenInclude(q => q.Questions)
            .FirstOrDefaultAsync(n => n.Id == id);

    public async Task DeleteAsync(int id)
    {
        var note = await _db.Notes
            .Include(n => n.Quizzes)
            .ThenInclude(q => q.Questions)
            .FirstOrDefaultAsync(n => n.Id == id);

        if (note is null) return;

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, string fileName, string summary)
    {
        var note = await _db.Notes.FindAsync(id)
            ?? throw new InvalidOperationException("Note not found");

        note.FileName = fileName;
        note.Summary = summary;

        await _db.SaveChangesAsync();
    }
}