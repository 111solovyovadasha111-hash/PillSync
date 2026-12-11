using PillSync.Models;

namespace PillSync.Ai.Cache;
public sealed record ProductEvidence(
    ProductVerdict Verdict,
    string? Evidence,
    string? SourceUrl);
