using System.Text.Json;

namespace BookLibrary.Middleware;

public class NotFoundRoutesMiddleware(
    RequestDelegate next,
    ILogger<NotFoundRoutesMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        logger.LogInformation("Invoke async");
        await next(context);

        if (context.GetEndpoint() == null && context.Response.StatusCode == 404)
        {
            context.Response.Clear();
            context.Response.StatusCode = 404;
            context.Response.ContentType = "application/json";

            var response = new
            {
                success = false,
                message = "Route not found",
                path = context.Request.Path.ToString(),
                timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };
            
            string json=JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}