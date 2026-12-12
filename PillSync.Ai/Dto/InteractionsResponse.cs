using PillSync.DTO;

namespace PillSync.Ai.Dto;

public record InteractionsResponse(
    CheckStatus Status,
    IReadOnlyList<DrugInteraction> Interactions,
    string? Message)
{
    public string Disclaimer => AiTexts.Disclaimer;
}