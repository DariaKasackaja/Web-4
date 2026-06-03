using BookLibrary.Models;

namespace BookLibrary.Services;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync(string? author, string? sortBy);
    Task<Book?> GetByIdAsync(int id);
    Task<Book>  CreateAsync(Book book);
    Task<Book?> UpdateAsync(int id, Book book);
    Task<bool> DeleteAsync(int id);
    
    Task<bool> ExistISBNAsync(string isbn);

    Task<IEnumerable<Book>> GetAllBooksFromAuthorAsync(int id);
    Task<IEnumerable<Book>> GetAllWithDetailsAsync();
    
    Task<IEnumerable<Statistics>> GetStatisticsAsync();
}