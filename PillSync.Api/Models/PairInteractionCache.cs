namespace PillSync.Api.Models;

public class PairInteractionCache
{
    public string PairKey { get; set; } = string.Empty;   // "ингр|форма|ингр|форма", отсортировано
    public string Verdict { get; set; } = string.Empty;   // Contraindicated | Caution | NotFound
    public string? Summary { get; set; }
    public string? SourceUrl { get; set; }
    public string ParserVersion { get; set; } = string.Empty;
    public DateTime CheckedAt { get; set; }               // UTC
    public DateTime ExpiresAt { get; set; }               // UTC
}