namespace PillSync.Models;

/// <summary>
/// Кэш результатов проверки взаимодействия пар препаратов.
/// </summary>
public class PairInteractionCache
{
    /// <summary>Ключ пары.</summary>
    public string PairKey { get; set; } = string.Empty;

    /// <summary>Вердикт (Contraindicated, Caution, NotFound).</summary>
    public string Verdict { get; set; } = string.Empty;

    /// <summary>Краткое описание взаимодействия.</summary>
    public string? Summary { get; set; }

    /// <summary>Ссылка на источник.</summary>
    public string? SourceUrl { get; set; }

    /// <summary>Версия парсера.</summary>
    public string ParserVersion { get; set; } = string.Empty;

    /// <summary>Дата проверки (UTC).</summary>
    public DateTime CheckedAt { get; set; }

    /// <summary>Дата истечения срока действия кэша (UTC).</summary>
    public DateTime ExpiresAt { get; set; }
}