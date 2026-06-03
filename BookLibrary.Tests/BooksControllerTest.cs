using System.Collections.Concurrent;
using System.Reflection;
using BookLibrary.Controllers;
using BookLibrary.Models;
using BookLibrary.Services;
using BookLibrary.Validators;
using Castle.Core.Logging;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;


namespace BookLibrary.Tests;

public class BooksControllerTest
{
    private readonly Mock<IBookRepository> _mockRepository;
    private readonly Mock<ILogger<BooksController>> _mockLogger;
    private readonly Mock<IValidator<Book>> _mockValidator;
    private readonly BooksController _controller;

    public BooksControllerTest()
    {
        _mockRepository = new Mock<IBookRepository>();
        _mockLogger = new Mock<ILogger<BooksController>>();
        _mockValidator = new Mock<IValidator<Book>>();
        
        _controller = new BooksController(
            _mockLogger.Object,
            _mockValidator.Object,
            _mockRepository.Object
        );
    }
    

    [Fact]
    public async Task GetAll_ReturnsAllBooks()
    {
        var testBooks = new List<Book>
        {
            new Book { Id = 1, Title = "Война и мир" },
            new Book { Id = 2, Title = "Анна Каренина" }
        };

        _mockRepository
            .Setup(r => r.GetAllAsync(null, null))
            .ReturnsAsync(testBooks);

        var result = await _controller.GetAll(null, null);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var books = Assert.IsType<List<Book>>(okResult.Value);
        Assert.Equal(2, books.Count);
    }

    [Fact]
    public async Task GetAll_WithAuthorFilter_CallsRepositoryWithCorrectParameter()
    {
        var author = "Толстой";
        _mockRepository
            .Setup(r => r.GetAllAsync(author, null))
            .ReturnsAsync(new List<Book>());

        await _controller.GetAll(author, null);

        _mockRepository.Verify(r => r.GetAllAsync(author, null), Times.Once);
    }

    [Fact]
    public async Task GetById_WithValidId_ReturnsBook()
    {
        var testBook = new Book { Id = 1, Title = "Война и мир" };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(testBook);

        var result = await _controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var book = Assert.IsType<Book>(okResult.Value);
        Assert.Equal(1, book.Id);
        Assert.Equal("Война и мир", book.Title);
    }

    [Fact]
    public async Task GetById_WithInvalidId_ReturnsNotFound()
    {
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync(null as Book);

        var result = await _controller.GetById(999);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task Create_WithValidBook_ReturnsCreated()
    {
        var newBook = new Book
        {
            Title = "Новая книга",
            ISBN = "123-45-6789-012-3",
            PublicationYear = 2024,
            AuthorId = 1,
            CategoryId = 1
        };

        var createdBook = new Book { Id = 1, Title = "Новая книга" };

        _mockValidator
            .Setup(v => v.ValidateAsync(newBook, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _mockRepository.Setup(r => r.ExistISBNAsync(newBook.ISBN)).ReturnsAsync(false);
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<Book>())).ReturnsAsync(createdBook);

        var result = await _controller.Create(newBook);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var book = Assert.IsType<Book>(createdResult.Value);
        Assert.Equal(1, book.Id);
    }

    [Fact]
    public async Task Update_WithValidData_ReturnsOk()
    {
        var updatedBook = new Book { Title = "Обновлённая книга", AuthorId = 1, CategoryId = 1 };
        
        _mockValidator
            .Setup(v => v.ValidateAsync(updatedBook, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
            
        _mockRepository.Setup(r => r.ExistISBNAsync(It.IsAny<string>())).ReturnsAsync(false);
        _mockRepository.Setup(r => r.UpdateAsync(1, updatedBook)).ReturnsAsync(updatedBook);

        var result = await _controller.Update(1, updatedBook);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var book = Assert.IsType<Book>(okResult.Value);
        Assert.Equal("Обновлённая книга", book.Title);
    }

    
}