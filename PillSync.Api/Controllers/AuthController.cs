using Microsoft.AspNetCore.Mvc;
using PillSync.Api.Handlers;
using PillSync.DTO;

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
}