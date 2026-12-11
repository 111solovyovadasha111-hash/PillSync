using System.Text.Json.Serialization;

namespace PillSync.Models;

public enum FrequencyKind
{
    Daily,
    EveryNDays,
    EveryNWeeks,
    EveryNMonths,
    AsNeeded
}