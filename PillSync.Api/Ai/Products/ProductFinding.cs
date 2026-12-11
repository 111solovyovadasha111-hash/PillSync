using PillSync.Api.Models;

namespace PillSync.Api.Ai.Products;
public record ProductFinding(string Medication, ProductVerdict Verdict, string? Evidence, string? SourceUrl);