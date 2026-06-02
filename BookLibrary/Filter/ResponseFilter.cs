using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BookLibrary.Logging;

public class ResponseFilter : IAlwaysRunResultFilter
{
    private readonly ILogger<ResponseFilter> _logger;

    public ResponseFilter(ILogger<ResponseFilter> logger)
    {
        _logger = logger;
    }
    public void OnResultExecuted(ResultExecutedContext context)
    {
    }

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult objectResult && 
            objectResult.Value != null &&
            objectResult.StatusCode >= 200 && 
            objectResult.StatusCode <= 299 &&
            !IsAlreadyWrapped(objectResult.Value))
        {
            var response = new
            {
                success = true,
                data = objectResult.Value,
                message = "Operation completed successfully"
            };
            
            objectResult.Value = response;
        }
    }

    private bool IsAlreadyWrapped(object value)
    {
        var type = value.GetType();
        return type.GetProperty("success") != null;
    }
}