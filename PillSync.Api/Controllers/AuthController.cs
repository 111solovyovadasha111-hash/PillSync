using Microsoft.AspNetCore.Mvc;
using PillSync.Api.Handlers;
using PillSync.DTO;
using Microsoft.AspNetCore.Authorization;

namespace PillSync.Api.Controllers;

/// <summary>
/// Контроллер для аутентификации и регистрации пользователей.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthHandler _handler;

    public AuthController(AuthHandler handler)
    {
        _handler = handler;
    }

    /// <summary>
    /// Отправляет код регистрации на указанный email.
    /// </summary>
    [HttpPost("send-registration-code")]
    public async Task<IActionResult> SendRegistrationCode([FromBody] SendRegistrationCodeDto dto)
    {
        var (success, message) = await _handler.SendRegistrationCodeAsync(dto);
        
        return !success ? StatusCode(429, message) : Ok(new { Message = message });
    }

    /// <summary>
    /// Регистрирует нового пользователя по коду подтверждения.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var (success, error) = await _handler.RegisterAsync(dto);
        
        if (!success) return BadRequest(error);
        return Ok(new { Message = "Пользователь успешно зарегистрирован. Теперь войдите." });
    }

    /// <summary>
    /// Выполняет вход пользователя и возвращает JWT-токен.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var (token, error) = await _handler.LoginAsync(dto);
        
        if (token == null) return Unauthorized(error);
        return Ok(new { Token = token });
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(
    [FromBody] ForgotPasswordRequestDto dto)
    {
        await _handler.RequestPasswordResetAsync(dto);

        // Ответ одинаковый, существует ли такой аккаунт и удалось ли отправить письмо.
        return Ok(new
        {
            Message = "Если аккаунт с таким адресом и подтверждённой почтой существует, мы отправили ссылку для сброса пароля."
        });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordRequestDto dto)
    {
        var (success, error) = await _handler.ResetPasswordAsync(dto);

        if (!success)
            return BadRequest(new { Error = error });

        return Ok(new
        {
            Message = "Пароль изменён. Теперь войдите с новым паролем."
        });
    }
}