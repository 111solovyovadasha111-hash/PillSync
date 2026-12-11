using System.Text.Json.Serialization;

namespace PillSync.Ai;
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InteractionSeverity
{
    None,
    Minor,
    Moderate,
    Major
}