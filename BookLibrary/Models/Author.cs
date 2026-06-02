using System.ComponentModel.DataAnnotations;

namespace BookLibrary.Models;

public class Author
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Имя должно быть указано")]
    public string FirstName { get; set; }
    
    [Required(ErrorMessage = "Фамилия должна быть указана")]
    public string LastName { get; set; }

    public string? Bio;
}