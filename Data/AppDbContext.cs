using System.IO;
using Microsoft.EntityFrameworkCore;
using wordish_app.Models;

namespace wordish_app.Data;

public class AppDbContext : DbContext
{
    public DbSet<FlashcardSet> FlashcardSets { get; set; }
    public DbSet<Card> Cards => Set<Card>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "wordish.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }
}