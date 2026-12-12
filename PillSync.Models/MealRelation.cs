namespace PillSync.Models;

/// <summary>
/// Отношение приема препарата к приему пищи.
/// </summary>
public enum MealRelation
{
    /// <summary>Неизвестно.</summary>
    Unknown,

    /// <summary>Независимо от еды.</summary>
    Independent,

    /// <summary>Во время еды.</summary>
    WithMeal,

    /// <summary>До еды.</summary>
    BeforeMeal,

    /// <summary>После еды.</summary>
    AfterMeal,

    /// <summary>Натощак.</summary>
    Fasting,

    /// <summary>До или после еды.</summary>
    BeforeOrAfterMeal
}