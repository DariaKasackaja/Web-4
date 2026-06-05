using BookLibrary.Models;
using BookLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController : ControllerBase
{
    
    private readonly IBookRepository _bookRepository;
    private readonly ILogger<AuthorsController> _logger;

    public AuthorsController(ILogger<AuthorsController> logger, IBookRepository bookRepository)
    {
        _logger = logger;
        _bookRepository = bookRepository;
    }

    [HttpGet("{id}/books")]
    public async Task<ActionResult<AuthorDto>> GetBooksFromAuthor(int id)
    {
        _logger.LogInformation("Get book from author id {id}", id);
        
        var author = await _bookRepository
            .GetAllBooksFromAuthorAsync(id);
        if (author == null)
        {
            return NotFound(new { message = "Author not found." });
        }
        return Ok(author);
    }    
}