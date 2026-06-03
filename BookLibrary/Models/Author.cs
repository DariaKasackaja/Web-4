using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookLibrary.Models;

public class Author
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Имя должно быть указано")]
    public string FirstName { get; set; }  = string.Empty;
    
    [Required(ErrorMessage = "Фамилия должна быть указана")]
    public string LastName { get; set; }  = string.Empty;

    public string? Bio {get; set;}
    
    public ICollection<Book> Books { get; set; } = new List<Book>();
}