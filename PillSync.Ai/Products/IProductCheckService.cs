namespace PillSync.Ai;
/// <summary>
/// извлекает информацию о взаимодействии препаратов и продукта. (searchApi -> парс ответа через ии)
/// </summary>
public interface IProductCheckService
{
    Task<ProductCheckResult> CheckAsync(string product, IReadOnlyList<MedicationInput> meds,
        CancellationToken ct = default);
}