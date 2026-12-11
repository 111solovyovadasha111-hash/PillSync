using PillSync.Api.Models;

namespace PillSync.Api.Ai.Dto;
public record ProductCheckResponse(
    ProductVerdict Verdict,
    string Product,
    IReadOnlyList<ProductFinding> Findings,
    string Message)
{
    public string Disclaimer => AiTexts.Disclaimer;
}