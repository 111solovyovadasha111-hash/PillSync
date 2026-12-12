using System.Text.Json.Serialization;

namespace PillSync.DTO;

/// <summary>
/// Статус проверки взаимодействий.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CheckStatus
{
    /// <summary>Проверка успешно завершена.</summary>
    Completed,
    
    /// <summary>Недостаточно данных для проверки.</summary>
    InsufficientData
}