namespace wordish_app.Models;

public class Card
{
    public int Id { get; set;  }
    public string Term { get; set; } = string.Empty;
    public string Definition { get; set; } = string.Empty;
    
    public int FlashCarId { get; set; }
    public FlashcardSet? FlashcardSet { get; set; }

}