using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PillSync.DTO;
using PillSync.Api.Services;

namespace PillSync.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MedicationsController : ControllerBase
{
    private readonly IMedicationService _medicationService;
    private readonly IValidator<MedicationCreateDto> _createValidator;
    private readonly IValidator<MedicationUpdateDto> _updateValidator;

    public MedicationsController(IMedicationService medicationService, 
        IValidator<MedicationCreateDto> createValidator,
        IValidator<MedicationUpdateDto> updateValidator)
    {
        _medicationService = medicationService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    private string? GetCurrentUserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var meds = await _medicationService.GetAllForUserAsync(userId);
        return Ok(meds);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MedicationCreateDto dto)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        try
        {
            var medication = await _medicationService.CreateAsync(userId, dto);
            return Ok(medication);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MedicationUpdateDto dto)
    {
        
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        
        var validationResult = await _updateValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        try
        {
            var success = await _medicationService.UpdateAsync(userId, id, dto);
            if (!success) return NotFound(new { error = "Препарат не найден." });
            
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var success = await _medicationService.DeleteAsync(userId, id);
        if (!success) return NotFound(new { error = "Препарат не найден." });

        return NoContent();
    }
}