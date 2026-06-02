using System.Collections.Concurrent;
using System.Reflection;
using BookLibrary.Controllers;
using BookLibrary.Models;
using BookLibrary.Validators;
using Castle.Core.Logging;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;


namespace BookLibrary.Tests;

public class BooksControllerTest
{
    private readonly Mock<ILogger<BooksController>> _logger;
    private readonly BooksController _controller;
    private readonly Mock<IValidator<Book>> _validatorMock;
    
    public BooksControllerTest()
    {
        _logger = new Mock<ILogger<BooksController>>();
        _validatorMock = new Mock<IValidator<Book>>();
        _controller = new BooksController(_logger.Object, _validatorMock.Object);

    }

    [Fact]
    public void GetAllBooks()
    {
        var result = _controller.GetAll(null, null);
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        
        var books = okResult?.Value as IEnumerable<Book>;
        books.Should().NotBeNull();
        books?.Count().Should().Be(3);
    }

    [Fact]
    public void GetAllBooksWithAutor()
    {
        var result = _controller.GetAll("Макс", null);
        var okResult = result.Result as OkObjectResult;
        var books = okResult?.Value as IEnumerable<Book>;
        
        books.Should().NotBeNull();
        books?.Count().Should().Be(1);
    }
    
    [Theory]
    [InlineData("Джек", 1)]      
    [InlineData("Макс", 1)]      
    [InlineData("Александр", 1)]
    [InlineData("Дюма", 1)]     
    [InlineData("Пушкин", 0)]   
    [InlineData("лондон", 1)]   
    [InlineData("ФРАЙ", 1)]     
    public void GetAllBooksWithAutorEx(string author, int expectedCount)
    {
        var result = _controller.GetAll(author, null);
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
    
        var books = okResult?.Value as IEnumerable<Book>;
        books.Should().NotBeNull();
        books?.Count().Should().Be(expectedCount);
    }
    
    [Fact]
    public void GetAllWithSortByTitle()
    {
        var result = _controller.GetAll(null, "title");
        var okResult = result.Result as OkObjectResult;
        var books = okResult?.Value as List<Book>;
        
        books.Should().NotBeNull();
        books.Should().BeInAscendingOrder(b => b.Title);
    }
    
    
    [Theory]
    [InlineData(1, true, 204)]
    [InlineData(999, false, 404)]
    [InlineData(-1, false, 404)]
    [InlineData(0, false, 404)]
    public void DeleteBookIds(int id, bool shouldExist, int expectedStatusCode)
    {
        var loggerMock = new Mock<ILogger<BooksController>>();
        var validatorMock = new Mock<IValidator<Book>>();
        var controller = new BooksController(loggerMock.Object, validatorMock.Object);
        
        var result = controller.Delete(id);
        if (expectedStatusCode == 204)
        {
            var noContentResult = result as NoContentResult;
            noContentResult.Should().NotBeNull();
            noContentResult?.StatusCode.Should().Be(expectedStatusCode);
        }
        else
        {
            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult.Should().NotBeNull();
            notFoundResult?.StatusCode.Should().Be(expectedStatusCode);
        }
    }
    
    [Fact]
    public void GetByIdWhenBookDoesNotExist()
    {
        var result = _controller.GetById(999);
        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult?.StatusCode.Should().Be(404);
    }
    
    [Fact]
    public void GetByIdWhenBookExist()
    {
        var result = _controller.GetById(2);
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult?.StatusCode.Should().Be(200);
    }
    
    
    [Fact]
    public async Task Create_WhenBookIsValid_ShouldReturnCreatedAtAction()
    {
        // Arrange
        var book = new Book
        {
            Title = "New Book",
            Author = "New Author",
            ISBN = "999-99-9999-999-9",
            PublicationYear = 2023,
            Genre = "Test",
            IsAvailable = true
        };
        
        _validatorMock.Setup(v => v.ValidateAsync(book, default))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        // Act
        var result = await _controller.Create(book);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        createdResult?.StatusCode.Should().Be(201);
        createdResult?.ActionName.Should().Be(nameof(BooksController.GetById));
    }
    
    [Fact]
    public async Task CreateWhenBookIsValid()
    {
        // Arrange
        var book = new Book
        {
            Title = "Айболит",
            Author = "Чуковский",
            ISBN = "999-11-9999-111-9",
            PublicationYear = 2023,
            Genre = "Сказка",
            IsAvailable = true
        };
        
        _validatorMock.Setup(v => v.ValidateAsync(book, default))
            .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        // Act
        var result = await _controller.Create(book);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        createdResult?.StatusCode.Should().Be(201);
        createdResult?.ActionName.Should().Be(nameof(BooksController.GetById));
    }
    
    [Fact]
    public async Task CreateWhenBookIsInvalid()
    {
        var book = new Book();
        var validationResult = new FluentValidation.Results.ValidationResult();
        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("Title", "Title is required"));
        
        _validatorMock.Setup(v => v.ValidateAsync(book, default))
            .ReturnsAsync(validationResult);
        var result = await _controller.Create(book);
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult?.StatusCode.Should().Be(400);
    }
    
}