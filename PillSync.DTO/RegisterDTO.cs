namespace PillSync.DTO;

/// <summary>
/// DTO для регистрации нового пользователя.
/// </summary>
public class RegisterDto
{
    /// <summary>Email пользователя.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Пароль пользователя.</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>5-значный код подтверждения из письма.</summary>
    public string Code { get; set; } = string.Empty;
}