using System.Text.Json;

namespace PillSync.Ai;

/// <summary>
/// Разбор json из ответа ии
/// Общий для правила еды и проверки продукта.
/// </summary>
internal static class AiJson
{
    /// <summary>
    /// Возвращает документ или null. Причина неудачи — в reason
    /// </summary>
    public static JsonDocument? ReadObject(string? raw, out string? reason)
    {
        reason = null;
        if (string.IsNullOrWhiteSpace(raw))
        {
            reason = "empty";
            return null;
        }

        var start = raw.IndexOf('{');
        var end = raw.LastIndexOf('}');
        if (start < 0 || end <= start)
        {
            reason = "no-json";
            return null;
        }

        try
        {
            return JsonDocument.Parse(raw[start..(end + 1)]);
        }
        catch (JsonException)
        {
            reason = "parse";
            return null;
        }
    }

    public static string? GetString(JsonElement root, string name) =>
        root.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String
            ? p.GetString()
            : null;
}