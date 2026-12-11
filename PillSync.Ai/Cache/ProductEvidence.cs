using PillSync.Models;

namespace PillSync.Ai;
public sealed record ProductEvidence(
    ProductVerdict Verdict,
    string? Evidence,
    string? SourceUrl);
