using PillSync.Models;

namespace PillSync.Ai;

internal sealed record ProductVerdictCheck(ProductVerdict Verdict, string? Evidence, string? Reason);