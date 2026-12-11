using System.Text.Json.Serialization;

namespace PillSync.Ai;
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CheckStatus
{
    Completed,
    InsufficientData
}