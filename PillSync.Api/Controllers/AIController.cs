using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
using PillSync.Api.Data;
using PillSync.Api.Models;

namespace PillSync.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/ai")]
public class AiController(
    AppDbContext db,
    IYandexAiClient ai,
    IGroundedSearchClient search,
    IMealRelationResolver meals,
    IWebHostEnvironment env,
    ILogger<AiController> log) : ControllerBase
{
    private const int MaxMedications = 6;

    // ===== Основной эндпоинт =====

    [HttpPost("interaction-check")]
    [ProducesResponseType(typeof(InteractionCheckResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckInteractions(
        [FromBody] InteractionCheckByIdsRequest request, CancellationToken ct)
    {
        var ids = request.MedicationIds?.Distinct().ToList() ?? [];
        if (ids.Count == 0)
            return BadRequest(new { error = "Передайте хотя бы один препарат." });
        if (ids.Count > MaxMedications)
            return BadRequest(new { error = $"Не больше {MaxMedications} препаратов за запрос." });

        // UserId только из JWT, никогда из тела запроса
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Unauthorized();

        // Фильтр по владельцу прямо в запросе
        var meds = await db.Medications
            .Where(m => m.UserId == userId && ids.Contains(m.Id))
            .AsNoTracking()
            .ToListAsync(ct);

        // Чужой и несуществующий ID неотличимы: один и тот же ответ
        if (meds.Count != ids.Count)
            return NotFound(new { error = "Один или несколько препаратов не найдены." });

        var inputs = meds.Select(ToInput).ToList();

        foreach (var input in inputs)
            if (ValidateSettings(input) is { } err)
                return BadRequest(new { error = err });
        var aiRequest = new InteractionCheckRequest(meds.Select(ToInput).ToList());

        try
        {
            var result = await ai.CheckInteractionsAsync(aiRequest, ct);
            return Ok(result);
        }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "AI check failed");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Сервис проверки временно недоступен. Попробуйте позже." });
        }
    }

    // ===== Тестовые эндпоинты (только Development) =====

    // POST api/ai/test/pair
    // Тело: { "a": { ...MedicationInput }, "b": { ...MedicationInput } }
    // Одна пара через Search API, без расписания
    [HttpPost("test/pair")]
    [AllowAnonymous]
    public async Task<IActionResult> TestPair([FromBody] PairTestRequest request, CancellationToken ct)
    {
        if (!env.IsDevelopment()) return NotFound();
        if (request.A is null || request.B is null)
            return BadRequest(new { error = "Укажите препараты a и b." });

        var evidence = await search.CheckPairAsync(request.A, request.B, ct);
        return Ok(evidence);                                               
    }

    // POST api/ai/test/meal
    // Тело: { ...MedicationInput }
    // Правило приёма относительно еды: Search API + YandexGPT + проверка цитаты
    [HttpPost("test/meal")]
    [AllowAnonymous]
    public async Task<IActionResult> TestMeal([FromBody] MedicationInput inn, CancellationToken ct)
    {
        if (!env.IsDevelopment()) return NotFound();

        var fact = await meals.ResolveAsync(inn, ct);                           // проверить сигнатуру
        return Ok(fact);                                                        // MealFact
    }

    // POST api/ai/test/parse
    // Разбор сохранённого текста ответа Search API, без сети
    [HttpPost("test/parse")]
    [AllowAnonymous]
    public IActionResult TestParse([FromBody] TestParseRequest request)
    {
        if (!env.IsDevelopment()) return NotFound();

        var (verdict, summary) = SearchAnswerParser.Classify(request.Raw);
        return Ok(new { verdict, summary });
    }

    // POST api/ai/test/schedule
    // Расписание только через IntakePlanner: без ИИ и без поиска
    [HttpPost("test/schedule")]
    [AllowAnonymous]
    public IActionResult TestSchedule([FromBody] List<MedicationInput> medications)
    {
        if (!env.IsDevelopment()) return NotFound();
        if (medications is null || medications.Count == 0)
            return BadRequest(new { error = "Передайте хотя бы один препарат." });

        foreach (var m in medications)
            if (ValidateSettings(m) is { } err)
                return BadRequest(new { error = err });

        return Ok(IntakePlanner.Build(medications, [], null));
    }

    // ===== Маппинг =====

    private static MedicationInput ToInput(Medication m) =>
        new(m.Name, m.ActiveIngredient, m.Dose, m.DoseUnit,
            new IntakeSettings(m.Frequency, m.Interval, m.DosesPerDay,
                               m.MealRelation, m.MealOffsetMinutes));   // проверить порядок и типы
    private static string? ValidateSettings(MedicationInput m)
    {
        if (m.Intake is null) return null;   // планировщик подставит IntakeSettings.Default
        if (m.Intake.DosesPerDay is < 1 or > 4)
            return $"Приёмов в день: от 1 до 4, передано {m.Intake.DosesPerDay}.";
        if (m.Intake.OffsetMinutes is < 0 or > 240)
            return "Смещение относительно еды: от 0 до 240 минут.";
        return null;
    }

}


public record TestParseRequest(string Raw);
public record PairTestRequest(MedicationInput? A, MedicationInput? B);

