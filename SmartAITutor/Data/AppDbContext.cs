using Microsoft.EntityFrameworkCore;
using SmartAITutor.Models;

namespace SmartAITutor.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<NoteDocument> Notes => Set<NoteDocument>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Store List<string> options as a delimited string (simple for SQLite)
        modelBuilder.Entity<QuizQuestion>()
            .Property(q => q.Options)
            .HasConversion(
                v => string.Join('|', v),
                v => v.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList());
    }
}