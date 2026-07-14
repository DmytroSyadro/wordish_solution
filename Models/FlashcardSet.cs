namespace wordish_app.Models;

public class FlashcardSet
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<Card> Cards { get; set; } = new List<Card>(); 
}