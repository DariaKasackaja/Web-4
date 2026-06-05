using BookLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Services;

public class BookRepository(ApplicationDbContext context) : IBookRepository
{
    public async Task<IEnumerable<BookDTO>> GetAllAsync(string? author, string? sortBy)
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
        
        return await query
            .Select(book => new BookDTO(book))
            .ToListAsync();
    }

    public async Task<BookDTO?> GetByIdAsync(int id)
    {
        var book = await context.Books
            .Include(book => book.Author)
            .Include(book => book.Category)
            .Where(b => b.Id == id)
            .Select(book => new BookDTO(book))
            .FirstOrDefaultAsync();
        return book;
    }
    

    public async Task<BookDTO> CreateAsync(Book book)
    {
        if(book.AuthorId > 0)
            book.Author = await context
                .Authors.FindAsync(book.AuthorId);
         
        if(book.CategoryId > 0)
            book.Category = await context
                .Categories.FindAsync(book.CategoryId);
        
        context.Books.Add(book);
        await context.SaveChangesAsync();
        return new BookDTO(book);
    }

    public async Task<BookDTO?> UpdateAsync(int id, Book book)
    {
        if ( id != book.Id )
            return null;
        
        var oldBook = await context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Where(b =>( b.Id == id && b.ISBN == book.ISBN) )
            .FirstOrDefaultAsync();
        
        if(oldBook == null)
            return null;
        
        oldBook.Id = book.Id;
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
        return new BookDTO(oldBook);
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

    public async Task<AuthorDto?> GetAllBooksFromAuthorAsync(int id)
    {
        var author = await context.Authors
            .Where(a => a.Id == id)
            .Include(a => a.Books)
            .ThenInclude(b => b.Category)
            .Select(a => new AuthorDto
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName,
                Bio = a.Bio ?? "Unknown",
                books = a.Books.Select(b => new BookWithoutAuthorDTO
                {
                    Id = b.Id,
                    Title = b.Title,
                    ISBN = b.ISBN,
                    PublicationYear = b.PublicationYear,
                    IsAvailable = b.IsAvailable,
                    categoryName = b.Category != null 
                        ? b.Category.Name : "Unknown",
                }).ToList()
                
            }).FirstOrDefaultAsync();
        return author;
    }

    public async Task<IEnumerable<BookDtoAll>> GetAllWithDetailsAsync()
    {
        return await context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Select(book => new BookDtoAll
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                PublicationYear = book.PublicationYear,
                IsAvailable =  book.IsAvailable,
                
                CategoryId = book.CategoryId,
                CategoryName = book.Category!= null 
                    ? book.Category.Name : "Unknown",
                CategoryDescription = book.Category != null 
                    ? book.Category.Description  : "Unknown",
                
                AuthorId =  book.AuthorId,
                AuthorFirstName = book.Author != null 
                    ? book.Author.FirstName : "Unknown",
                AuthorLastName =  book.Author != null
                    ? book.Author.LastName : "Unknown",
                AuthorBio =  book.Author != null
                    ? book.Author.Bio   : "Unknown"
            })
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