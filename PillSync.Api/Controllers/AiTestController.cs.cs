using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PillSync.Ai;
using PillSync.DTO;
using PillSync.Api.Services;

namespace PillSync.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/ai/test")]
public class AiTestController(
    IWebHostEnvironment env,
    IPairInteractionChecker pairs,
    IInteractionChecker ai,
    IMealRelationResolver meals,
    IProductCheckService products) : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!env.IsDevelopment())
            context.Result = NotFound();

        base.OnActionExecuting(context);
    }
    /// <summary>
    /// POST api/ai/test/pair
    /// Тело: { "a": { ...MedicationInput }, "b": { ...MedicationInput } }
    /// Одна пара через Search API, без расписания
    /// </summary>

    [HttpPost("pair")]
    public async Task<IActionResult> TestPair([FromBody] PairTestRequest? request, CancellationToken ct)
    {
        if (request?.A is null || request.B is null)
            return BadRequest(new { error = "Укажите препараты a и b." });

        if (string.IsNullOrWhiteSpace(request.A.Name) || string.IsNullOrWhiteSpace(request.B.Name))
            return BadRequest(new { error = "У каждого препарата должно быть название." });

        var evidence = await pairs.CheckAsync(request.A, request.B, ct);
        return Ok(evidence);
    }
    /// <summary>
    /// POST api/ai/test/interactions
    /// Тело: [ { ...MedicationInput }, ... ]
    /// Полная проверка через CheckInteractionsAsync (статус, пары, предупреждения)
    /// </summary>
   
    [HttpPost("interactions")]
    public async Task<IActionResult> TestInteractions(
        [FromBody] List<MedicationInput>? meds, CancellationToken ct)
    {
        if (meds is null || meds.Count == 0)
            return BadRequest(new { error = "Нужен хотя бы один препарат." });

        if (meds.Count > OwnedMedicationLoader.MaxMedications)
            return BadRequest(new { error = $"Не больше {OwnedMedicationLoader.MaxMedications} препаратов." });

        if (meds.Any(m => m is null || string.IsNullOrWhiteSpace(m.Name)))
            return BadRequest(new { error = "У каждого препарата должно быть название." });

        var result = await ai.CheckInteractionsAsync(new InteractionCheckRequest(meds), ct);
        return Ok(result);
    }
    /// <summary>
    /// POST api/ai/test/meal
    /// Тело: { ...MedicationInput }
    /// Правило приёма относительно еды: Search API + YandexGPT + проверка цитаты
    /// </summary>
    [HttpPost("meal")]
    public async Task<IActionResult> TestMeal([FromBody] MedicationInput? medication, CancellationToken ct)
    {
        if (medication is null || string.IsNullOrWhiteSpace(medication.Name))
            return BadRequest(new { error = "Укажите препарат с названием." });

        var fact = await meals.ResolveAsync(medication, ct);
        return Ok(fact);
    }
    /// <summary>
    /// POST api/ai/test/food-interaction
    /// Тело: { "medication": { ...MedicationInput }, "product": "алкоголь" }
    /// Один препарат и один продукт: Search API + YandexGPT + кэш продуктов
    /// </summary>
    [HttpPost("food-interaction")]
    public async Task<IActionResult> TestFoodInteraction(
        [FromBody] FoodInteractionTestRequest? request, CancellationToken ct)
    {
        var product = ProductInputRules.Normalize(request?.Product);
        if (product is null)
            return BadRequest(new { error = "Укажите продукт: от 2 до 100 букв, цифр и знаков препинания." });

        var medication = request?.Medication;
        if (medication is null || string.IsNullOrWhiteSpace(medication.Name))
            return BadRequest(new { error = "Укажите препарат medication с названием." });

        var result = await products.CheckAsync(product, [medication], ct);
        return Ok(result);   // ProductCheckResult: Verdict и Findings
    }

    public sealed record FoodInteractionTestRequest(MedicationInput? Medication, string? Product);
    public sealed record PairTestRequest(MedicationInput? A, MedicationInput? B);
}