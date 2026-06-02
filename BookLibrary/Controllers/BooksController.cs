using FluentValidation;
using System.Collections.Concurrent;
using BookLibrary.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private static readonly ConcurrentDictionary<int, Book> _books = new ();

    private readonly ILogger<BooksController> _logger;
    private readonly IValidator<Book> _validator;
    private static int _id = 1;

    public BooksController(ILogger<BooksController> logger, IValidator<Book> validator)
    {
        _logger = logger;
        _validator = validator;
        
        if(_books.IsEmpty)
            AddBooks();
    }
    
    private void AddBooks() {
        _logger.LogInformation("Adding books");

        var books = new[]
        {
            new Book
            {
                Id = _id++,
                Title = "Мартин Иден",
                Author = "Джек Лондон",
                ISBN = "342-23-9003-897-1",
                PublicationYear = 1909,
                Genre = "Роман",
                IsAvailable = true
            },
            new Book
            {
                Id = _id++,
                Title = "Лабиринты Ехо",
                Author = "Макс Фрай",
                ISBN = "290-11-9976-767-5",
                PublicationYear = 1996,
                Genre = "Фантастика",
                IsAvailable = true
            },
            new Book
            {
                Id = _id++,
                Title = "Граф Монте-Кристо",
                Author = "Александр Дюма",
                ISBN = "111-22-3344-556-7",
                PublicationYear = 1844,
                Genre = "Роман",
                IsAvailable = false
            }

        };
        
        foreach(var book in books) 
            _books.TryAdd(book.Id, book);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Book>> Update(int id, Book book)
    {
        _logger.LogInformation("Updating book {id}", id);
        var validatorResult = await _validator.ValidateAsync(book);
        if (!validatorResult.IsValid)
        {
            _logger.LogWarning("Validation failed: {Errors}", validatorResult.Errors);
            return BadRequest(validatorResult.Errors);
        }

        if (!_books.ContainsKey(id))
        {
            _logger.LogWarning("Book not found");
            return NotFound(new { message = "Book not found" });
        }

        book.Id = id;
        _books[id] = book;
        return Ok(book);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        _logger.LogInformation("Deleting book {id}", id);
       
       if( _books.TryRemove(id, out _)) return  NoContent();
       return NotFound(new { message = "Book not found" });
    }
    
    

    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetAll(string? author,  string? sortBy)
    {
        _logger.LogInformation("Getting all books");
        var booksQvery = _books.Values.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(author))
        {
            _logger.LogInformation("Getting all books with author {author}", author);
            booksQvery = booksQvery
                .Where(book => 
                    book.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(sortBy) && sortBy == "title")
        {
            booksQvery = booksQvery.OrderBy(book => book.Title);
        }
        else if (sortBy == "author")
        {
            booksQvery = booksQvery.OrderBy(book => book.Author);
        }
        return Ok(booksQvery.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Book> GetById(int id)
    {
        _logger.LogInformation("Getting book by id={id}", id);
        if(_books.TryGetValue(id, out var book))
            return Ok (book);
        
        return NotFound(new { message = "Book not found" });
    }

    [HttpPost]
    public async Task<ActionResult<Book>> Create(Book book) //  явном виде Create([FromBody] Book book)
    {
        _logger.LogInformation("Createing new book");
        var validatorResult = await _validator.ValidateAsync(book);
        if (!validatorResult.IsValid)
        {
            _logger.LogWarning("Validation failed: {Errors}",validatorResult.Errors);
            return BadRequest(validatorResult.Errors);
        }

        if (_books.Values.Select(currentBook => currentBook.ISBN)
            .Contains(book.ISBN, StringComparer.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Book already exists");
            return Conflict(new { message = "Book already exists"});
        }

        book.Id = _id++;
        _books.TryAdd(book.Id, book);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }
}