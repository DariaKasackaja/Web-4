using BookLibrary.Models;
using BookLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController: ControllerBase
{
    private readonly IBookRepository _bookRepository;
    private readonly ILogger<AuthorsController> _logger;

    public CategoriesController(ILogger<AuthorsController> logger,
        IBookRepository bookRepository)
    {
        _logger = logger;
        _bookRepository = bookRepository;
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<IEnumerable<Statistics>>> GetCategoryStatistics()
    {
        _logger.LogInformation("Get statistics");
        
        var statistics = await _bookRepository.GetStatisticsAsync();

        if (statistics == null)
        {
            return NotFound(new { message = "No statistics found" });
        }
        
        return Ok(statistics);
    }

}