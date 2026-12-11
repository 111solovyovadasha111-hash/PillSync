
using PillSync.Models;

namespace PillSync.Ai;
public record ProductCheckResult(ProductVerdict Verdict, IReadOnlyList<ProductFinding> Findings);