using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PillSync.Api.Services;
using PillSync.DTO;

namespace PillSync.Api.Controllers;

/// <summary>
/// Контроллер для построения плана приема препаратов (без ИИ).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlannerController : ControllerBase
{
    /// <summary>
    /// Строит план приема препаратов с учетом взаимодействий (через IntakePlanner).
    /// </summary>
    [HttpPost("schedule-plan")]
    [ProducesResponseType(typeof(IntakePlanner.Plan), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetSchedulePlan([FromBody] SchedulePlanRequest request)
    {
        if (request.Medications.Count == 0)
            return BadRequest(new { error = "Передайте хотя бы один препарат." });

        foreach (var m in request.Medications)
        {
            if (m.Intake is not null && m.Intake.DosesPerDay is < 1 or > 4)
                return BadRequest(new { error = $"Приёмов в день: от 1 до 4, передано {m.Intake.DosesPerDay}." });
        }

        var plan = IntakePlanner.Build(request.Medications, request.Interactions ?? Array.Empty<DrugInteraction>());
        return Ok(plan);
    }
}
