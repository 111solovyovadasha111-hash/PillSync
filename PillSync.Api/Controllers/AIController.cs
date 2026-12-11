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


    // POST api/ai/interactions - только взаимодейсивия (результат кэширется)
    [HttpPost("interactions")]
    [ProducesResponseType(typeof(InteractionsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInteractions(
        [FromBody] InteractionCheckByIdsRequest request, CancellationToken ct)
    {
        var (meds, error) = await LoadOwnedAsync(request.MedicationIds, ct);
        if (error is not null) return error;

        try
        {
            var inputs = meds!.Select(ToInput).ToList();
            var result = await ai.CheckInteractionsAsync(new InteractionCheckRequest(inputs), ct);
            return Ok(result);
        }
        catch (AiUnavailableException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                "Сервис проверки временно недоступен. Попробуйте позже.");
        }
    }

    // POST api/ai/medications-intake
    // Для каждого препарата: как принимать относительно еды.
    // Сначала значение пользователя, потом поиск (результат кэшируется в резолвере)
    [HttpPost("medications-intake")]
    [ProducesResponseType(typeof(MedicationsIntakeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMedicationsIntake(
        [FromBody] InteractionCheckByIdsRequest request, CancellationToken ct)
    {
        var (meds, error) = await LoadOwnedAsync(request.MedicationIds, ct);
        if (error is not null) return error;

        var items = new List<MedicationIntakeInfo>();

        foreach (var med in meds!)
        {
            // правило уже задано пользователем -> поиск не запускаем
            if (med.MealRelation != MealRelation.Unknown)
            {
                items.Add(ToIntakeInfo(med, med.MealRelation, med.MealOffsetMinutes, null, fromUser: true));
                continue;
            }

            try
            {
                var fact = await meals.ResolveAsync(ToInput(med), ct);
                items.Add(ToIntakeInfo(med, fact.Relation, fact.OffsetMinutes, fact.SourceUrl, fromUser: false));
            }
            catch (AiUnavailableException ex)
            {
                // Сбой поиска не должен выглядеть как «можно в любое время»
                log.LogWarning(ex, "Meal rule lookup failed for medication {MedicationId}", med.Id);
                items.Add(ToIntakeInfo(med, MealRelation.Unknown, 0, null, fromUser: false,
                    recommendation: "Не удалось проверить условия приёма. Попробуйте позже или уточните у фармацевта."));
            }
        }

        return Ok(new MedicationsIntakeResponse(items));
    }

    private static MedicationIntakeInfo ToIntakeInfo(
        Medication m, MealRelation relation, int offset, string? sourceUrl, bool fromUser,
        string? recommendation = null) =>
        new(m.Id, m.Name, relation, offset, sourceUrl, fromUser,
            recommendation ?? IntakeText(relation, offset));

    private static string IntakeText(MealRelation relation, int offset) => relation switch
    {
        MealRelation.WithMeal => "Принимать во время еды.",
        MealRelation.BeforeMeal => $"Принимать за {offset} мин до еды.",
        MealRelation.AfterMeal => $"Принимать через {offset} мин после еды.",
        MealRelation.Fasting => "Принимать натощак.",
        MealRelation.Independent => "Приём пищи не влияет на приём.",
        MealRelation.BeforeOrAfterMeal => "Принимать до или после еды, но не во время.",
        _ => "Условия приёма в инструкции не найдены. Уточните у врача или фармацевта."
    };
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
                result.Verdict, product, result.Findings, MessageFor(result.Verdict)));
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

    // Тестовые методы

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

    [HttpPost("test/interactions")]
    [AllowAnonymous]
    public async Task<ActionResult<InteractionsResponse>> TestInteractions(
    [FromBody] List<MedicationInput>? meds, CancellationToken ct)
    {
        if (!env.IsDevelopment()) return NotFound();

        if (meds is null || meds.Count == 0)
            return BadRequest("Нужен хотя бы один препарат.");

        if (meds.Count > MaxMedications)
            return BadRequest($"Не больше {MaxMedications} препаратов.");

        if (meds.Any(m => m is null || string.IsNullOrWhiteSpace(m.Name)))
            return BadRequest("У каждого препарата должно быть название.");

        var result = await ai.CheckInteractionsAsync(new InteractionCheckRequest(meds), ct);
        return Ok(result);
    }

    // POST api/ai/test/meal
    // Тело: { ...MedicationInput }
    // Правило приёма относительно еды: Search API + YandexGPT + проверка цитаты
    [HttpPost("test/meal")]
    [AllowAnonymous]
    public async Task<IActionResult> TestMeal([FromBody] MedicationInput inn, CancellationToken ct)
    {
        if (!env.IsDevelopment()) return NotFound();

        var fact = await meals.ResolveAsync(inn, ct);                
        return Ok(fact);                                            
    }

    // POST api/ai/test/food-interaction
    // Тело: { "medication": { ...MedicationInput }, "product": "алкоголь" }
    // Взаимодействие одного препарата с продуктом: Search API + YandexGPT + кэш продуктов
    [HttpPost("test/food-interaction")]
    [AllowAnonymous]
    public async Task<IActionResult> TestFoodInteraction(
        [FromBody] FoodInteractionTestRequest request, CancellationToken ct)
    {
        if (!env.IsDevelopment()) return NotFound();

        var product = request.Product?.Trim() ?? "";
        if (!ProductPattern.IsMatch(product))
            return BadRequest(new { error = "Укажите продукт: от 2 до 100 букв, цифр и знаков препинания." });

        if (request.Medication is null)
            return BadRequest(new { error = "Укажите препарат medication." });

        var result = await products.CheckAsync(product, [request.Medication], ct);
        return Ok(result);   // ProductCheckResult: Verdict и Findings
    }


    private static MedicationInput ToInput(Medication m) =>
    new(
        m.Name,
        m.ActiveIngredient,
        m.Dose,
        m.DoseUnit,
        new IntakeSettings(
            m.Frequency,
            m.Interval,
            m.DosesPerDay,
            m.MealRelation,
            m.MealOffsetMinutes),
        m.ReleaseForm);
    private static string? ValidateSettings(MedicationInput m)
    {
        if (m.Intake is null) return null; 
        if (m.Intake.DosesPerDay is < 1 or > 4)
            return $"Приёмов в день: от 1 до 4, передано {m.Intake.DosesPerDay}.";
        if (m.Intake.OffsetMinutes is < 0 or > 240)
            return "Смещение относительно еды: от 0 до 240 минут.";
        return null;
    }

}


public record TestParseRequest(string Raw);
public record PairTestRequest(MedicationInput? A, MedicationInput? B);
public record FoodInteractionTestRequest(MedicationInput? Medication, string? Product);