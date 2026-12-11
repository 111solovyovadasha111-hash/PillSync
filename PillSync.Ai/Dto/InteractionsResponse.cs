namespace PillSync.Ai;

public record InteractionsResponse(
    CheckStatus Status,
    IReadOnlyList<DrugInteraction> Interactions,
    string? Message)
{
    public string Disclaimer => AiTexts.Disclaimer;
}