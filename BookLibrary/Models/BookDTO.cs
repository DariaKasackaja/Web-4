namespace BookLibrary.Models;

public class BookDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string authorFullName { get; set; } = string.Empty;
    public string categoryName { get; set; } = string.Empty;

    public BookDTO()
    {
    }

    public BookDTO(Book book)
    {
        Id = book.Id;
        Title = book.Title;
        PublicationYear = book.PublicationYear;
        IsAvailable = book.IsAvailable;
        authorFullName = book.Author != null
            ? $"{book.Author.FirstName} {book.Author.LastName}"
            : " - ";
        categoryName = book.Category != null
            ? $"{book.Category.Name}"
            : " - ";
        ISBN = book.ISBN;
    }
}