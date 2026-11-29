using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
using PillSync.Api.Data;

namespace PillSync.Api.Controllers;

[ApiController]
[Authorize] 
[Route("api/ai")]
public class AiController(
    AppDbContext db,
    IYandexAiClient ai,
    ILogger<AiController> log) : ControllerBase
{
    private const int MaxMedications = 20;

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

        var aiRequest = new InteractionCheckRequest(
            meds.Select(m => new MedicationInput(m.Name, m.ActiveIngredient, m.Dose, m.DoseUnit)).ToList());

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


    //// тест на нейронку
    [HttpPost("test-ai-direct")]
    [AllowAnonymous]
    public async Task<IActionResult> TestAiDirect(CancellationToken ct)
    {
        // Создаем тестовый запрос напрямую, без базы данных
        var aiRequest = new InteractionCheckRequest(
        [
            new MedicationInput("Эликвис", "Апиксабан", "5", "мг"),
            new MedicationInput("Кардиомагнил", "Ацетилсалициловая кислота + Магния гидроксид", "75", "мг"),
            new MedicationInput("Клопидогрел", "Клопидогрел", "75", "мг"),
            new MedicationInput("Кеторол экспресс", "Кеторолак", "10", "мг")
        ]);

        try
        {
            // Напрямую дергаем YandexGPT через ваш клиент
            var result = await ai.CheckInteractionsAsync(aiRequest, ct);
            return Ok(result);
        }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "AI check failed");
            return StatusCode(StatusCodes.Status502BadGateway, new { error = ex.Message });
        }
    }


    // тестовый тест, существует только в debug сборке
#if DEBUG
    private static MedicationInput M(string name, string? inn, string dose = "1", string unit = "мг") =>
        new(name, inn, dose, unit);

    private static readonly Dictionary<string, MedicationInput[]> DevScenarios =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["pair"] = [M("Зокор", "Симвастатин", "20"), M("Клацид", "Кларитромицин", "500")],
            ["none"] = [M("Парацетамол", "Парацетамол", "500"), M("Аскорбиновая кислота", "Аскорбиновая кислота", "500")],
            ["one"] = [M("Аспирин", "Ацетилсалициловая кислота", "100")],
            ["three"] = [M("Дигоксин", "Дигоксин", "0.25"), M("Кордарон", "Амиодарон", "200"), M("Омез", "Омепразол", "20")],
            ["bleeding"] = [M("Эликвис", "Апиксабан", "5"),
                       M("Кардиомагнил", "Ацетилсалициловая кислота + Магния гидроксид", "75"),
                       M("Клопидогрел", "Клопидогрел", "75"),
                       M("Кеторол экспресс", "Кеторолак", "10")],
            ["warfarin"] = [M("Варфарин", "Варфарин", "5"), M("Трихопол", "Метронидазол", "500")],
            ["serotonin"] = [M("Зивокс", "Линезолид", "600"), M("Золофт", "Сертралин", "50")],
            ["tizanidine"] = [M("Сирдалуд", "Тизанидин", "4"), M("Ципролет", "Ципрофлоксацин", "500")],
            ["colchicine"] = [M("Колхицин", "Колхицин", "1"), M("Клацид", "Кларитромицин", "500")],
            ["lithium"] = [M("Литий карбонат", "Литий", "300"), M("Нурофен", "Ибупрофен", "400")],
            ["unknown"] = [M("Блаблаол", null), M("Аспирин", "Ацетилсалициловая кислота", "100")],
        };

    [HttpGet("dev/test-ai")]
    [AllowAnonymous]
    public async Task<IActionResult> TestAi(
        [FromQuery] string? scenario,
        [FromServices] IWebHostEnvironment env,
        CancellationToken ct,
        [FromQuery] bool withIngredient = true)
    {
        if (!env.IsDevelopment()) return NotFound();

        if (scenario is null || !DevScenarios.TryGetValue(scenario, out var meds))
            return BadRequest(new { error = "Неизвестный сценарий", scenarios = DevScenarios.Keys });

        // Режим «только по названию»: убираем действующее вещество
        var sent = withIngredient
            ? meds
            : meds.Select(m => m with { ActiveIngredient = null }).ToArray();

        try
        {
            var result = await ai.CheckInteractionsAsync(new InteractionCheckRequest(sent), ct);
            return Ok(new { scenario, withIngredient, sent, result });   // видно и что отправили, и что вернулось
        }
        catch (AiUnavailableException ex)
        {
            log.LogWarning(ex, "AI check failed");
            return StatusCode(StatusCodes.Status502BadGateway, new { error = ex.Message });
        }
    }
#endif
}