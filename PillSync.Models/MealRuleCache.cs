namespace PillSync.Models;

/// <summary>
/// Кэш правил приема препарата относительно еды.
/// </summary>
public class MealRuleCache
{
    /// <summary>Действующее вещество препарата.</summary>
    public string ActiveIngredient { get; set; } = string.Empty;

    /// <summary>Форма выпуска ("Tablet", "Injection" и т.д.).</summary>
    public string ReleaseForm { get; set; } = "Unknown";

    /// <summary>Отношение к еде (WithMeal, BeforeMeal и т.д.).</summary>
    public string Relation { get; set; } = string.Empty;

    /// <summary>Смещение в минутах (0..240).</summary>
    public int OffsetMinutes { get; set; }

    /// <summary>Ссылка на источник.</summary>
    public string? SourceUrl { get; set; }

    /// <summary>Версия парсера.</summary>
    public string ParserVersion { get; set; } = string.Empty;

    /// <summary>Дата проверки (UTC).</summary>
    public DateTime CheckedAt { get; set; }

    /// <summary>Дата истечения срока действия кэша (UTC).</summary>
    public DateTime ExpiresAt { get; set; }
}