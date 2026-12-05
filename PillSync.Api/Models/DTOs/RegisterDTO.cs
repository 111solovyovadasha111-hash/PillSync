using System.ComponentModel.DataAnnotations;

namespace PillSync.Api.Models.Dtos;

public class RegisterDto
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{5}$", ErrorMessage = "На указанную почту отправлен пятизначный код, введите его.")]
    public string Code { get; set; } = string.Empty;
}