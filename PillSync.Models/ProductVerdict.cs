using System.Text.Json.Serialization;

namespace PillSync.Models;

/// <summary>
/// Вердикт совместимости препарата с продуктом.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProductVerdict
{
    /// <summary>Неизвестно.</summary>
    Unknown = 0,

    /// <summary>Разрешено.</summary>
    Allowed = 1,

    /// <summary>Есть ограничения.</summary>
    Limited = 2,

    /// <summary>Противопоказано.</summary>
    Forbidden = 3
}