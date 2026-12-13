using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PillSync.Api.Handlers;
using PillSync.DTO;

namespace PillSync.Api.Controllers;

/// <summary>
/// Контроллер для управления препаратами пользователя.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MedicationsController : ControllerBase
{
    private readonly MedicationsHandler _handler;

    public MedicationsController(MedicationsHandler handler)
    {
        _handler = handler;
    }

    private string? GetCurrentUserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

    /// <summary>
    /// Возвращает список всех препаратов пользователя.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var meds = await _handler.GetAllAsync(userId);
        return Ok(meds);
    }

    /// <summary>
    /// Создает новый препарат для пользователя.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MedicationCreateDto dto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var (result, errors) = await _handler.CreateAsync(userId, dto);
        
        if (errors != null) return BadRequest(errors);
        return Ok(result);
    }

    /// <summary>
    /// Обновляет существующий препарат.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MedicationUpdateDto dto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var (success, errors) = await _handler.UpdateAsync(userId, id, dto);
        
        if (errors != null) return BadRequest(errors);
        if (!success) return NotFound(new { error = "Препарат не найден." });
        
        return NoContent();
    }

    /// <summary>
    /// Удаляет препарат пользователя.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var success = await _handler.DeleteAsync(userId, id);
        if (!success) return NotFound(new { error = "Препарат не найден." });

        return NoContent();
    }
}