using System.Text.Json.Serialization;

namespace PillSync.DTO;
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InteractionSeverity
{
    None,
    Minor,
    Moderate,
    Major
}