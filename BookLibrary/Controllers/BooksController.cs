using FluentValidation;
using System.Collections.Concurrent;
using BookLibrary.Models;
using BookLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private static readonly ConcurrentDictionary<int, Book> _books = new ();

    private readonly ILogger<BooksController> _logger;
    private readonly IValidator<Book> _validator;
    private readonly IBookRepository _bookRepository;

    public BooksController(ILogger<BooksController> logger, 
        IValidator<Book> validator,
        IBookRepository bookRepository)
    {
        _logger = logger;
        _validator = validator;
        _bookRepository = bookRepository;
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Book>> Update(int id, Book book)
    {
        _logger.LogInformation("Updating book {id}", id);
        var newBook =  await _bookRepository.UpdateAsync(id, book);
        return Ok(newBook);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        _logger.LogInformation("Deleting book {id}", id);
       
       if( _books.TryRemove(id, out _)) return  NoContent();
       return NotFound(new { message = "Book not found" });
    }
    
    

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetAll(string? author,  string? sortBy)
    {
        _logger.LogInformation("Getting all books");
        var books = await _bookRepository.GetAllAsync(author, sortBy);
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetById(int id)
    {
        _logger.LogInformation("Getting book by id={id}", id);
        
        var book = await _bookRepository.GetByIdAsync(id);
        
        if(book != null)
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

        if (await _bookRepository.ExistISBNAsync(book.ISBN))
        {
            _logger.LogWarning("Book already exists");
            return Conflict(new { message = "Book already exists"});
        }

        var newBook = await _bookRepository.CreateAsync(book);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, newBook);
    }

    [HttpGet("with-details")]
    public async Task<ActionResult<IEnumerable<object>>> GetBooksWithDetails()
    {
        _logger.LogInformation("Getting all books");

        var books = await _bookRepository
            .GetAllWithDetailsAsync();
        
        return Ok(books);
    }
}