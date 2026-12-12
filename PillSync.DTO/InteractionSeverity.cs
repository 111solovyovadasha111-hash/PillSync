using System.Text.Json.Serialization;

namespace PillSync.DTO;

/// <summary>
/// Степень тяжести взаимодействия препаратов.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InteractionSeverity
{
    /// <summary>Взаимодействие не выявлено.</summary>
    None,
    
    /// <summary>Незначительное взаимодействие.</summary>
    Minor,
    
    /// <summary>Умеренное взаимодействие, требуется контроль врача.</summary>
    Moderate,
    
    /// <summary>Серьезное взаимодействие, противопоказано.</summary>
    Major
}