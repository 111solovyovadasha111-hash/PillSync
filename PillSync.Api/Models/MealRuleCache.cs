namespace PillSync.Api.Models;

public class MealRuleCache
{
    public string ActiveIngredient { get; set; } = string.Empty;
    public string Relation { get; set; } = string.Empty;
    public int OffsetMinutes { get; set; }
    public string? SourceUrl { get; set; }
    public string ParserVersion { get; set; } = string.Empty;
    public DateTime CheckedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}