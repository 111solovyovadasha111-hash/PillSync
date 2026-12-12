using PillSync.Models;

namespace PillSync.Ai;
public record ProductCheckResponse(
    ProductVerdict Verdict,
    string Product,
    IReadOnlyList<ProductFinding> Findings,
    string Message)
{
    public string Disclaimer => AiTexts.Disclaimer;
}