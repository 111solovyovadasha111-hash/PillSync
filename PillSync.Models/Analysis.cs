namespace PillSync.Models;

/// <summary>
/// Сущность анализа (лабораторного исследования).
/// </summary>
public class Analysis
{
    /// <summary>Уникальный идентификатор анализа.</summary>
    public int Id { get; set; }

    /// <summary>Идентификатор пользователя-владельца.</summary>
    public string? UserId { get; set; }

    /// <summary>Название анализа.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Дата сдачи анализа.</summary>
    public DateTime Date { get; set; }
}