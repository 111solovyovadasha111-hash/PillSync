using System.Text.Json;

namespace PillSync.Ai;

// Разбор JSON из ответа YandexGPT. Общий для правила еды и проверки продукта.
internal static class AiJson
{
    // Возвращает документ или null. Причина неудачи — в reason (код для лога).
    // Вызывающий освобождает документ через using.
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

    // Строковое поле или null. Не бросает исключение, если поля нет или тип не строка.
    public static string? GetString(JsonElement root, string name) =>
        root.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String
            ? p.GetString()
            : null;
}