using PillSync.Models;

namespace PillSync.Ai;
public record ProductFinding(string Medication, ProductVerdict Verdict, string? Evidence, string? SourceUrl);