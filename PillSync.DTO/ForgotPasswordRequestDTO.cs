using System.ComponentModel.DataAnnotations;

namespace PillSync.DTO;

public class ForgotPasswordRequestDto
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}