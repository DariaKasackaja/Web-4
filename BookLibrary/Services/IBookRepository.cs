using BookLibrary.Models;

namespace BookLibrary.Services;

public interface IBookRepository
{
    Task<IEnumerable<BookDTO>> GetAllAsync(string? author, string? sortBy);
    Task<BookDTO?> GetByIdAsync(int id);
    Task<BookDTO>  CreateAsync(Book book);
    Task<BookDTO?> UpdateAsync(int id, Book book);
    Task<bool> DeleteAsync(int id);
    
    Task<bool> ExistISBNAsync(string isbn);

    Task<AuthorDto?> GetAllBooksFromAuthorAsync(int id);
    Task<IEnumerable<BookDtoAll>> GetAllWithDetailsAsync();
    
    Task<IEnumerable<Statistics>> GetStatisticsAsync();
}