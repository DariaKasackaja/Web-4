using System.ComponentModel.DataAnnotations;
using BookLibrary.Validators;

namespace BookLibrary.Models;

public class Book
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Название обязательно должно быть указано.")] 
    public string Title { get; set; } = string.Empty;
    
    
    [Required(ErrorMessage = "Автор обязательно должен быть указан.")]
    public string Author { get; set; } = string.Empty;
    
    
    [CustomIsbnValidation]
    public string ISBN { get; set; } = string.Empty;
    
    
    public int PublicationYear { get; set; }
    public string Genre { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
}