using BookLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Services;

public class BookRepository(ApplicationDbContext context) : IBookRepository
{
    public async Task<IEnumerable<Book>> GetAllAsync(string? author, string? sortBy)
    {
        var query = context.Books
            .Include(book => book.Author)
            .Include(book => book.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(author))
        {
            query = query.Where(book => book.Author !=null &&(
                book.Author.FirstName.Contains(author) ||
                book.Author.LastName.Contains(author)));
        }

        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            if(sortBy.Equals("title", StringComparison.OrdinalIgnoreCase))
                query = query.OrderBy(book => book.Title);
            else if(sortBy.Equals("author", StringComparison.OrdinalIgnoreCase))
                query = query.OrderBy(book => book.Author.LastName);
        }

        return await query.ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        var book = await context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);
        
        return book;
    }

    public async Task<Book> CreateAsync(Book book)
    {
        if(book.AuthorId > 0)
            book.Author = await context
                .Authors.FindAsync(book.AuthorId);
         
        if(book.CategoryId > 0)
            book.Category = await context
                .Categories.FindAsync(book.CategoryId);
        
        context.Books.Add(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<Book?> UpdateAsync(int id, Book book)
    {
        var oldBook = await context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);
        
        if(oldBook == null)
            return null;
        
        oldBook.Title = book.Title;
        oldBook.ISBN = book.ISBN;
        oldBook.PublicationYear = book.PublicationYear;
        oldBook.IsAvailable = book.IsAvailable;

        if (book.AuthorId != oldBook.AuthorId)
        {
            oldBook.AuthorId = book.AuthorId;
            oldBook.Author = await context
                .Authors.FindAsync(book.AuthorId);
        }

        if (book.CategoryId != oldBook.CategoryId)
        {
            oldBook.CategoryId = book.CategoryId;
            oldBook.Category = await context
                .Categories.FindAsync(book.CategoryId);
        }
        
        await context.SaveChangesAsync();
        return oldBook;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await context.Books.FindAsync(id);
        if( book == null )
            return false;

        try
        {
            context.Books.Remove(book);
            var res = await context.SaveChangesAsync();
            return res > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ExistISBNAsync(string isbn)
    {
        var query = context.Books.Where(book => book.ISBN == isbn);
        return await query.AnyAsync();
    }

    public async Task<IEnumerable<Book>> GetAllBooksFromAuthorAsync(int id)
    {
        var books = await context.Books
            .Include(b => b.Category)
            .Where(b => b.AuthorId == id)
            .ToListAsync();
        return books;
    }

    public async Task<IEnumerable<Book>> GetAllWithDetailsAsync()
    {
        return await context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Statistics>> GetStatisticsAsync()
    {
        return await context.Books
            .Include(book => book.Category)
            .GroupBy(b => b.Category!.Name)
            .Select(g => new Statistics
            {
                Name = g.Key,
                BookCount = g.Count(),
                PublicationYear = Math.Round(g.Average(b => b.PublicationYear), 2)
            })
            .ToListAsync();
    }
}