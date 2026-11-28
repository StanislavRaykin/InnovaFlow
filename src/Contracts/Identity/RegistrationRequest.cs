using System.ComponentModel.DataAnnotations;

namespace Contracts.Identity;

public class RegistrationRequest
{
    [Required(ErrorMessage = "Името е задължително.")]
    public required string FullName { get; set; }

    [Required(ErrorMessage = "Имейлът е задължителен."), EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Паролата е задължителна."), MinLength(8, ErrorMessage = "Паролата трябва да съдържа минимум 8 символа.")]
    public required string Password { get; set; }

    [Required(ErrorMessage = "Потвърдете паролата."), Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
    public required string ConfirmPassword { get; set; }
}
