using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PillSync.Ai;
using PillSync.Ai.Dto;
using PillSync.Ai.Products;
using PillSync.Api.Extensions;
using PillSync.Api.Mapping;
using PillSync.Api.Services;
using PillSync.Models;

namespace PillSync.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/ai")]
public class AiController(
    IYandexAiClient ai,
    IProductCheckService products,
    IOwnedMedicationLoader medications,
    IMedicationIntakeService intake) : ControllerBase
{
    /// <summary>
    /// POST api/ai/interactions: только взаимодействия (результат кэшируется)
    /// </summary>
    [HttpPost("interactions")]
    [ProducesResponseType(typeof(InteractionsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInteractions(
        [FromBody] InteractionCheckByIdsRequest request, CancellationToken ct)
    {
        var (meds, error) = await LoadAsync(request.MedicationIds, ct);
        if (error is not null) return error;

        var inputs = meds!.Select(m => m.ToAiInput()).ToList();
        var result = await ai.CheckInteractionsAsync(new InteractionCheckRequest(inputs), ct);
        return Ok(result);
    }

    /// <summary>
    /// POST api/ai/medications-intake: как принимать препарат относительно еды (результат кэшируется)
    /// </summary>
    [HttpPost("medications-intake")]
    [ProducesResponseType(typeof(MedicationsIntakeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMedicationsIntake(
        [FromBody] InteractionCheckByIdsRequest request, CancellationToken ct)
    {
        var (meds, error) = await LoadAsync(request.MedicationIds, ct);
        if (error is not null) return error;

        return Ok(await intake.GetAsync(meds!, ct));
    }

    /// <summary>
    /// POST api/ai/product-check: взаимодействие препаратов и продукта (результат кэшируется)
    /// Тело: { "medicationIds": [1, 2], "product": "алкоголь" }
    /// </summary>
    [HttpPost("product-check")]
    [ProducesResponseType(typeof(ProductCheckResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckProduct(
        [FromBody] ProductCheckRequest request, CancellationToken ct)
    {
        var product = ProductInputRules.Normalize(request.Product);
        if (product is null)
            return BadRequest(new { error = "Укажите продукт: от 2 до 100 букв, цифр и знаков препинания." });

        var (meds, error) = await LoadAsync(request.MedicationIds, ct);
        if (error is not null) return error;

        var inputs = meds!.Select(m => m.ToAiInput()).ToList();
        var result = await products.CheckAsync(product, inputs, ct);

        return Ok(new ProductCheckResponse(
            result.Verdict, product, result.Findings, ProductVerdictMessage.For(result.Verdict)));
    }

    /// <summary>
    /// Загрузка препаратов текущего пользователя и перевод ошибок в HTTP-ответ.
    /// </summary>
    private async Task<(IReadOnlyList<Medication>? Meds, IActionResult? Error)> LoadAsync(
        IReadOnlyList<int>? ids, CancellationToken ct)
    {
        var userId = User.GetUserId();
        if (userId is null)
            return (null, Unauthorized());

        var result = await medications.LoadAsync(userId, ids, ct);
        if (result.IsSuccess)
            return (result.Medications, null);

        IActionResult error = result.Error switch
        {
            MedicationLoadError.NoIds => BadRequest(new { error = "Передайте хотя бы один препарат." }),
            MedicationLoadError.TooMany => BadRequest(new
            {
                error = $"Не больше {OwnedMedicationLoader.MaxMedications} препаратов за запрос."
            }),
            _ => NotFound(new { error = "Один или несколько препаратов не найдены." })
        };

        return (null, error);
    }
}