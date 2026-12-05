namespace PillSync.Api.Models;

public class PairInteractionCache
{
    public string PairKey { get; set; } = string.Empty;
    public string Verdict { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? SourceUrl { get; set; }
    public string ParserVersion { get; set; } = string.Empty;
    public DateTime CheckedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}