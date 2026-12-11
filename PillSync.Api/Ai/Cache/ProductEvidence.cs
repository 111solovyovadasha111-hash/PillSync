using PillSync.Api.Models;

namespace PillSync.Api.Ai.Cache;
public sealed record ProductEvidence(
    ProductVerdict Verdict,
    string? Evidence,
    string? SourceUrl);
