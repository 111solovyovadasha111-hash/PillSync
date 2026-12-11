namespace PillSync.Api.Ai.Dto;
public record DrugInteraction(
    string DrugA, string DrugB, InteractionSeverity Severity,
    string Description, string Recommendation, string? Source = null);
