using System.Net;
using System.Net.Http.Json;
using BookLibrary.Logging;
using BookLibrary.Middleware;
using BookLibrary.Models;
using BookLibrary.Validators;
using FluentAssertions;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BookLibrary.Tests;

public class BooksControllerIntegrationTests : IDisposable
{
    private readonly TestServer _server;
    private readonly HttpClient _client;

    public BooksControllerIntegrationTests()
    {
        _server = new TestServer(new WebHostBuilder()
            .ConfigureServices(services =>
            {
                services.AddControllers();
                services.AddEndpointsApiExplorer();
                services.AddSwaggerGen();
                services.AddFluentValidationAutoValidation();
                services.AddValidatorsFromAssemblyContaining<BookValidator>();
                
                services.AddScoped<BooksExceptionFilter>();
                services.AddScoped<ResponseFilter>();
            }).Configure(app =>
            {
                app.UseMiddleware<NotFoundRoutesMiddleware>();
                app.UseRouting();
                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapControllers();
                });
            }));
        
        _client = _server.CreateClient();
    }

    [Fact]
    public async Task GetBookByIdWhenNotExists()
    {
        var response = await _client.GetAsync("/api/books/999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task NonExistentRoute()
    {
        var response = await _client.GetAsync("/api/test");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public void Dispose()
    {
        _client.Dispose();
        _server.Dispose();
    }
}