using System.ComponentModel.DataAnnotations;

namespace BookLibrary.Models;

public class Category
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [Index(nameof(Name), IsUnique = true)]
    public string Name { get; set; }
    public string? Description { get; set; }
}