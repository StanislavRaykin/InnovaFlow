using System.ComponentModel.DataAnnotations;

namespace Contracts.Identity;

public class LoginRequest
{
    [Required(ErrorMessage = "Имейлът е задължителен."), EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Паролата е задължителна.")]
    public required string Password { get; set; }
}
