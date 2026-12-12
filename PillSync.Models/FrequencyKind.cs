namespace PillSync.Models;

/// <summary>
/// Частота приема препарата.
/// </summary>
public enum FrequencyKind
{
    /// <summary>Каждый день.</summary>
    Daily,

    /// <summary>Каждые N дней.</summary>
    EveryNDays,

    /// <summary>Каждые N недель.</summary>
    EveryNWeeks,

    /// <summary>Каждые N месяцев.</summary>
    EveryNMonths,

    /// <summary>По необходимости.</summary>
    AsNeeded
}