namespace PillSync.DTO;

/// <summary>
/// DTO для входа в систему.
/// </summary>
public class LoginDto
{
    /// <summary>Email пользователя.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Пароль пользователя.</summary>
    public string Password { get; set; } = string.Empty;
}