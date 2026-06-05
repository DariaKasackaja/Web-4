namespace BookLibrary.Models;

public class BookWithoutAuthorDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string categoryName { get; set; } = string.Empty;
}