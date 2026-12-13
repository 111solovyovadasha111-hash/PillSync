using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PillSync.Api.Handlers;
using PillSync.DTO;

namespace PillSync.Api.Controllers;

/// <summary>
/// Контроллер для работы с профилем пользователя.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly ProfileHandler _handler;

    public ProfileController(ProfileHandler handler)
    {
        _handler = handler;
    }

    private string? GetCurrentUserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

    /// <summary>
    /// Возвращает профиль текущего пользователя.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var profile = await _handler.GetProfileAsync(userId);
        return Ok(profile);
    }

    /// <summary>
    /// Обновляет профиль текущего пользователя.
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UserProfileDto dto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var (success, errors) = await _handler.UpdateProfileAsync(userId, dto);
        
        if (errors != null) return BadRequest(errors);
        if (!success) return NotFound(new { error = "Пользователь не найден." });

        return Ok(new { message = "Профиль обновлён" });
    }
}