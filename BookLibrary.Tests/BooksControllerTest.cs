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
    private readonly Mock<IBookRepository> _mockRepo;
    private readonly Mock<ILogger<BooksController>> _mockLogger;
    private readonly Mock<IValidator<Book>> _mockValidator;
    private readonly BooksController _controller;

    public BooksControllerTest()
    {
        _mockRepo = new Mock<IBookRepository>();
        _mockLogger = new Mock<ILogger<BooksController>>();
        _mockValidator = new Mock<IValidator<Book>>();
        _controller = new BooksController(_mockLogger.Object,
            _mockValidator.Object,
            _mockRepo.Object);
    }
    

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithListOfBooks()
    {
        var expectedBooks = new List<BookDTO> { new BookDTO { Id = 1, Title = "Book 1" } };
        _mockRepo.Setup(repo => repo.GetAllAsync(null, null)).ReturnsAsync(expectedBooks);
        var result = await _controller.GetAll(null, null);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedBooks = Assert.IsType<List<BookDTO>>(okResult.Value);
        Assert.Single(returnedBooks);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOkResult()
    {
        var expectedBook = new BookDTO { Id = 1, Title = "Book 1" };
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(expectedBook);
        var result = await _controller.GetById(1);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedBook = Assert.IsType<BookDTO>(okResult.Value);
        Assert.Equal(1, returnedBook.Id);
    }

    [Fact]
    public async Task GetById_NonExistingId_ReturnsNotFound()
    {
        _mockRepo.Setup(repo => repo.GetByIdAsync(999)).ReturnsAsync((BookDTO?)null);
        var result = await _controller.GetById(999);
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task Create_ValidBook_ReturnsCreatedAtAction()
    {
        var book = new Book { Id = 1, Title = "New Book", ISBN = "1234567890" };
        var createdBook = new BookDTO { Id = 1, Title = "New Book" };
            
        _mockValidator.Setup(v => v.ValidateAsync(book, default)).ReturnsAsync(new ValidationResult());
        _mockRepo.Setup(repo => repo.ExistISBNAsync(book.ISBN)).ReturnsAsync(false);
        _mockRepo.Setup(repo => repo.CreateAsync(book)).ReturnsAsync(createdBook);

        var result = await _controller.Create(book);
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(BooksController.GetById), createdResult.ActionName);
    }

    [Fact]
     public async Task Create_InvalidBook_ReturnsBadRequest()
     {
        var book = new Book { Title = "" };
        var validationErrors = new List<ValidationFailure> { new ValidationFailure("Title", "Title is required") };
       
        _mockValidator.Setup(v => v.ValidateAsync(book, default)).ReturnsAsync(new ValidationResult(validationErrors));
        var result = await _controller.Create(book);
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Create_DuplicateISBN_ReturnsConflict()
    {
        var book = new Book { Id = 1, Title = "Book", ISBN = "1234567890" };
        
        _mockValidator.Setup(v => v.ValidateAsync(book, default)).ReturnsAsync(new ValidationResult());
        _mockRepo.Setup(repo => repo.ExistISBNAsync(book.ISBN)).ReturnsAsync(true);
        var result = await _controller.Create(book);
        Assert.IsType<ConflictObjectResult>(result.Result);
    }

    [Fact]
    public async Task Update_ExistingBook_ReturnsOkResult()
    {
       var book = new Book { Id = 1, Title = "Updated Book" };
       var updatedBook = new BookDTO { Id = 1, Title = "Updated Book" };
       
       _mockRepo.Setup(repo => repo.UpdateAsync(1, book)).ReturnsAsync(updatedBook);
       var result = await _controller.Update(1, book);
       var okResult = Assert.IsType<OkObjectResult>(result.Result);
       var returnedBook = Assert.IsType<BookDTO>(okResult.Value);
       Assert.Equal(1, returnedBook.Id);
    }

    [Fact]
    public async Task Update_NonExistingBook_ReturnsNotFound()
    {
        var book = new Book { Id = 999, Title = "Book" };
        
        _mockRepo.Setup(repo => repo.UpdateAsync(999, book)).ReturnsAsync((BookDTO?)null);
        var result = await _controller.Update(999, book);
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task Delete_ExistingBook_ReturnsOkWithMessage()
    {
        var bookDto = new BookDTO { Id = 1, Title = "Book" };
         
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(bookDto);
        _mockRepo.Setup(repo => repo.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistingBook_ReturnsNotFound()
    {
        _mockRepo.Setup(repo => repo.GetByIdAsync(999)).ReturnsAsync((BookDTO?)null);
        var result = await _controller.Delete(999);
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetBooksWithDetails_ReturnsOkResult()
    {
        var booksWithDetails = new List<BookDtoAll>
        {
            new BookDtoAll
            {
                Id = 1,
                Title = "Book",
                ISBN = "1234567890",
                PublicationYear = 2024,
                IsAvailable = true,
                AuthorId = 1,
                AuthorFirstName = "Author",
                AuthorLastName = "Name",
                AuthorBio = "Bio",
                CategoryId = 1,
                CategoryName = "Category",
                CategoryDescription = "Description"
            }
        };
    
        _mockRepo.Setup(repo => repo.GetAllWithDetailsAsync())
            .ReturnsAsync(booksWithDetails);
    
        var result = await _controller.GetBooksWithDetails();
    
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedBooks = Assert.IsType<List<BookDtoAll>>(okResult.Value);
        Assert.Single(returnedBooks);
        Assert.Equal(1, returnedBooks[0].Id);
        Assert.Equal("Book", returnedBooks[0].Title);
    }
}