using PillSync.Api.Models;

namespace PillSync.Api.Ai.Products;
public record ProductCheckResult(ProductVerdict Verdict, IReadOnlyList<ProductFinding> Findings);