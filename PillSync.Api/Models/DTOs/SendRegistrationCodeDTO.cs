using System.ComponentModel.DataAnnotations;

namespace PillSync.Api.Models.Dtos;

public class SendRegistrationCodeDto
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}