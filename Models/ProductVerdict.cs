using System.Text.Json.Serialization;

namespace PillSync.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProductVerdict
{ 
    Unknown = 0,
    Allowed = 1, 
    Limited = 2, 
    Forbidden = 3
}