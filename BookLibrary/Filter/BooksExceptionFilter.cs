using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookLibrary.Logging;

public class BooksExceptionFilter : IExceptionFilter
{
    private readonly ILogger<BooksExceptionFilter> _logger;

    public BooksExceptionFilter(ILogger<BooksExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, context.Exception.Message);

        var result = new
        {
            StatusCode = 500,
            Message = "Internal Server Error"
        };
        
        context.Result = new ObjectResult(result) { StatusCode = 500 };
        
        context.ExceptionHandled = true;
    }
}