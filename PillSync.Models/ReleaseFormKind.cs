namespace PillSync.Models;

/// <summary>
/// Форма выпуска препарата.
/// </summary>
public enum ReleaseFormKind
{
    /// <summary>Неизвестно.</summary>
    Unknown,

    /// <summary>Таблетка.</summary>
    Tablet,

    /// <summary>Инъекция.</summary>
    Injection,

    /// <summary>Раствор.</summary>
    Solution,

    /// <summary>Капли.</summary>
    Drops,

    /// <summary>Ингалятор.</summary>
    Inhaler,

    /// <summary>Порошок.</summary>
    Powder,

    /// <summary>Капсула.</summary>
    Capsule
}