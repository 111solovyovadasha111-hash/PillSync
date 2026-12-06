namespace PillSync.Api.Models;

public class MealRuleCache
{
    public string ActiveIngredient { get; set; } = string.Empty; // нижний регистр, например "омепразол"
    public string ReleaseForm { get; set; } = string.Empty;      // "Tablet", "Injection" и т. д.
    public string Relation { get; set; } = string.Empty;         // WithMeal | BeforeMeal | AfterMeal | Fasting | Independent | BeforeOrAfterMeal
    public int OffsetMinutes { get; set; }                       // 0..240
    public string? SourceUrl { get; set; }
    public string ParserVersion { get; set; } = string.Empty;
    public DateTime CheckedAt { get; set; }                      // UTC
    public DateTime ExpiresAt { get; set; }                      // UTC
}