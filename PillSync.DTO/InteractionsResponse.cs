using PillSync.DTO;

namespace PillSync.DTO;

public record InteractionsResponse(
    CheckStatus Status,
    IReadOnlyList<DrugInteraction> Interactions,
    string? Message)
{
    public string Disclaimer => ApiTexts.Disclaimer;
}