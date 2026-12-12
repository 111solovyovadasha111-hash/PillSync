namespace PillSync.Models;

/// <summary>
/// Кэш результатов проверки взаимодействия препарата с продуктом.
/// </summary>
public class ProductInteractionCache
{
    /// <summary>Ключ продукта (ингредиент|форма|продукт).</summary>
    public string ProductKey { get; set; } = string.Empty;

    /// <summary>Вердикт (Forbidden, Limited, Allowed).</summary>
    public string Verdict { get; set; } = string.Empty;

    /// <summary>Цитата из инструкции.</summary>
    public string? Evidence { get; set; }

    /// <summary>Ссылка на источник.</summary>
    public string? SourceUrl { get; set; }

    /// <summary>Версия парсера.</summary>
    public string ParserVersion { get; set; } = string.Empty;

    /// <summary>Дата проверки (UTC).</summary>
    public DateTime CheckedAt { get; set; }

    /// <summary>Дата истечения срока действия кэша (UTC).</summary>
    public DateTime ExpiresAt { get; set; }
}