namespace PillSync.DTO;

/// <summary>
/// DTO для отправки кода регистрации на email.
/// </summary>
public class SendRegistrationCodeDto
{
    /// <summary>Email пользователя.</summary>
    public string Email { get; set; } = string.Empty;
}