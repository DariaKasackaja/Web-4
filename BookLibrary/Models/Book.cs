using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BookLibrary.Validators;

namespace BookLibrary.Models;

public class Book
{
    [Key]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Название обязательно должно быть указано.")] 
    public string Title { get; set; } = string.Empty;
    
    
    [CustomIsbnValidation]
    public string ISBN { get; set; } = string.Empty;
    
    
    public int PublicationYear { get; set; }
    
    public bool IsAvailable { get; set; } = true;

    public int AuthorId{ get; set; }
    public int CategoryId {get; set;}
    
    [ForeignKey("AuthorId")]
    public Author? Author { get; set; }
    
    [ForeignKey("CategoryId")]
    public Category? Category { get; set; }

}