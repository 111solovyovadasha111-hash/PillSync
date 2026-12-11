using System.Text.Json.Serialization;

namespace PillSync.Api.Ai.Dto;
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InteractionSeverity
{
    None,
    Minor,
    Moderate,
    Major
}