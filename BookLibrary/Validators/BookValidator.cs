using FluentValidation;
using BookLibrary.Models;

namespace BookLibrary.Validators;

public class BookValidator : AbstractValidator<Book>
{
    public BookValidator()
    {
        RuleFor(book => book.Title).NotEmpty()
            .WithMessage($"Название должно быть указано.");
        
        RuleFor(book => book.AuthorId).GreaterThan(0)
            .WithMessage($"Автор должен быть указан.");
        RuleFor(book => book.CategoryId).GreaterThan(0)
            .WithMessage($"Жанр должен быть указан.");
        
        RuleFor(book => book.PublicationYear).InclusiveBetween(1000, DateTime.Now.Year)
            .WithMessage($"Год публикации должен быть в диапазоне от 1000 до {DateTime.Now.Year}.");
        
        RuleFor(book => book.ISBN).NotEmpty();
        RuleFor(b => b.ISBN)
            .NotEmpty().WithMessage("ISBN обязателен")
            .Matches(@"^\d{3}-\d{2}-\d{4}-\d{3}-\d{1}$")
            .WithMessage("ISBN должен быть в формате XXX-XX-XXXX-XXX-X");
    }
    
}