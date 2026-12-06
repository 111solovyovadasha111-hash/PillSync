using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
using PillSync.Api.Data;
using PillSync.Api.Models;
using System.Security.Claims;
using System.Text.RegularExpressions;
using PillSync.Api.Services;

namespace PillSync.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/ai")]
public class AiController(
    AppDbContext db,
    IYandexAiClient ai,
    IGroundedSearchClient search,
    IMealRelationResolver meals,
    IProductCheckService products,
    IWebHostEnvironment env,
    ILogger<AiController> log) : ControllerBase
{
    private const int MaxMedications = 6;
    private static readonly Regex ProductPattern = new(@"^[\p{L}\p{N} \-,.()]{2,100}$");

    // общая загрузка, проверка и вызов ИИ для обоих методов.
    // возвращает либо результат, либо готовый ответ с ошибкой.
    // загрузка препаратов текущего пользователя по id с проверкой владельца
    private async Task<(List<Medication>? Meds, IActionResult? Error)> LoadOwnedAsync(
        IReadOnlyList<int>? rawIds, CancellationToken ct)
    {
        var ids = rawIds?.Distinct().ToList() ?? [];
        if (ids.Count == 0)
            return (null, BadRequest(new { error = "Передайте хотя бы один препарат." }));
        if (ids.Count > MaxMedications)
            return (null, BadRequest(new { error = $"Не больше {MaxMedications} препаратов за запрос." }));

        // UserId только из JWT
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return (null, Unauthorized());

        var meds = await db.Medications
            .Where(m => m.UserId == userId && ids.Contains(m.Id))
            .AsNoTracking()
            .ToListAsync(ct);

        // чужой и несуществующий id неотличимы
        if (meds.Count != ids.Count)
            return (null, NotFound(new { error = "Один или несколько препаратов не найдены." }));

        return (meds, null);
    }

    private async Task<(InteractionCheckResult? Result, IActionResult? Error)> CheckByIdsAsync(
        IReadOnlyList<int>? rawIds, CancellationToken ct)
    {
        var (meds, error) = await LoadOwnedAsync(rawIds, ct);
        if (error is not null) return (null, error);

        var inputs = meds!.Select(ToInput).ToList();
        foreach (var input in inputs)
            if (ValidateSettings(input) is { } err)
                return (null, BadRequest(new { error = err }));

        try
        {
            var result = await ai.CheckInteractionsAsync(new InteractionCheckRequest(inputs), ct);
            return (result, null);
        }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "AI interaction check failed");
            return (null, StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Сервис проверки временно недоступен. Попробуйте позже." }));
        }
    }

    // POST api/ai/interaction-schedule - взаимодействия + расписания
    [HttpPost("interaction-schedule")]
    [ProducesResponseType(typeof(InteractionCheckResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckInteractions(
        [FromBody] InteractionCheckByIdsRequest request, CancellationToken ct)
    {
        var (result, error) = await CheckByIdsAsync(request.MedicationIds, ct);
        if (error is not null) return error;
        return Ok(result);
    }

    // POST api/ai/interactions - только взаимодейсивия
    [HttpPost("interactions")]
    [ProducesResponseType(typeof(InteractionsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInteractions(
        [FromBody] InteractionCheckByIdsRequest request, CancellationToken ct)
    {
        var (result, error) = await CheckByIdsAsync(request.MedicationIds, ct);
        if (error is not null) return error;
        return Ok(new InteractionsResponse(result!.Status, result.Interactions, result.Message));
    }

    // POST api/ai/meal-rule
    // Тело: { "medicationId": 5 }
    // Сначала значение пользователя, потом поиск и извлечение правила
    [HttpPost("meal-rule")]
    [ProducesResponseType(typeof(MealRuleResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMealRule([FromBody] MealRuleRequest request, CancellationToken ct)
    {
        // UserId только из JWT
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Unauthorized();

        var med = await db.Medications
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.MedicationId && m.UserId == userId, ct);

        // Чужой и несуществующий id неотличимы
        if (med is null)
            return NotFound(new { error = "Препарат не найден." });

        // правило, которое пользователь задал сам, важнее справочного. Поиск не запускаем
        if (med.MealRelation != MealRelation.Unknown)
            return Ok(new MealRuleResponse(med.MealRelation, med.MealOffsetMinutes, null, FromUser: true));

        try
        {
            var fact = await meals.ResolveAsync(ToInput(med), ct);
            return Ok(new MealRuleResponse(fact.Relation, fact.OffsetMinutes, fact.SourceUrl, FromUser: false));
        }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "Meal rule lookup failed");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Сервис временно недоступен. Попробуйте позже." });
        }
    }

    // POST api/ai/product-check
    // Тело: { "medicationIds": [1, 2], "product": "алкоголь" }
    // Можно ли принимать продукт с этими препаратами
    [HttpPost("product-check")]
    [ProducesResponseType(typeof(ProductCheckResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckProduct([FromBody] ProductCheckRequest request, CancellationToken ct)
    {
        var product = request.Product?.Trim() ?? "";
        if (!ProductPattern.IsMatch(product))
            return BadRequest(new { error = "Укажите продукт: от 2 до 100 букв, цифр и знаков препинания." });

        var (meds, error) = await LoadOwnedAsync(request.MedicationIds, ct);
        if (error is not null) return error;

        try
        {
            var inputs = meds!.Select(ToInput).ToList();
            var result = await products.CheckAsync(product, inputs, ct);
            return Ok(new ProductCheckResponse(
                result.Verdict, product, result.Findings, MessageFor(result.Verdict),
                InteractionCheckResult.DisclaimerText));
        }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "Product check failed");
            return StatusCode(StatusCodes.Status502BadGateway,
                new { error = "Сервис проверки временно недоступен. Попробуйте позже." });
        }
    }

    private static string MessageFor(ProductVerdict v) => v switch
    {
        ProductVerdict.Forbidden => "По инструкции сочетание противопоказано. Не принимайте вместе, пока не обсудите с врачом.",
        ProductVerdict.Limited => "Есть ограничения. Уточните условия у врача или фармацевта.",
        ProductVerdict.Allowed => "В инструкции прямо разрешено. Это не гарантия безопасности.",
        _ => "Не удалось подтвердить по инструкции. Это не значит, что можно."
    };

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

