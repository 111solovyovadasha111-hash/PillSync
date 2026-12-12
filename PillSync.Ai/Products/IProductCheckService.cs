namespace PillSync.Ai;

public interface IProductCheckService
{
    Task<ProductCheckResult> CheckAsync(string product, IReadOnlyList<MedicationInput> meds,
        CancellationToken ct = default);
}