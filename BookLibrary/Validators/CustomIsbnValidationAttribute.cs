using System.ComponentModel.DataAnnotations;

namespace BookLibrary.Validators;

public class CustomIsbnValidationAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext? validationContext)
    {
        if (value == null) 
            return new ValidationResult("ISBN не заполнен.");
        
        string isbn = value.ToString()!;
        var regex = new System
            .Text
            .RegularExpressions.Regex(@"^\d{3}-\d{2}-\d{4}-\d{3}-\d$");

        if (!regex.IsMatch(isbn))
        {
            return new ValidationResult("ISBN должен быть в формате XXX-XX-XXXX-XXX-X.");
        }
        
        return ValidationResult.Success;
    }
}