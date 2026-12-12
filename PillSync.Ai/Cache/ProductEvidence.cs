using PillSync.Models;

namespace PillSync.Ai;
public record ProductEvidence(
    ProductVerdict Verdict,
    string? Evidence,
    string? SourceUrl);
