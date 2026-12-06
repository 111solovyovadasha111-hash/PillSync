namespace PillSync.Api.Models;

public class ProductInteractionCache
{
    public string ProductKey { get; set; } = string.Empty;   // "ингр|форма|продукт", в нижнем регистре
    public string Verdict { get; set; } = string.Empty;      // Forbidden | Limited | Allowed
    public string? Evidence { get; set; }                    // цитата из инструкции
    public string? SourceUrl { get; set; }
    public string ParserVersion { get; set; } = string.Empty;
    public DateTime CheckedAt { get; set; }                  // UTC
    public DateTime ExpiresAt { get; set; }                  // UTC
}