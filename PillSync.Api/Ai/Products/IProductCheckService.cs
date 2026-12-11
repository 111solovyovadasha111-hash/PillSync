using PillSync.Api.Ai;
using PillSync.Api.Ai.Dto;
using PillSync.Api.Ai.Products;
namespace PillSync.Api.Ai;

public interface IProductCheckService
{
    Task<ProductCheckResult> CheckAsync(string product, IReadOnlyList<MedicationInput> meds,
        CancellationToken ct = default);
}