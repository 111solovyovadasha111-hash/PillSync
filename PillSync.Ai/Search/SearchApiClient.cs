using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace PillSync.Ai;

public class SearchApiClient(
    HttpClient http,
    IOptions<YandexAiOptions> opt,
    ILogger<SearchApiClient> log) : ISearchApiClient
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static DateTime _lastCall = DateTime.MinValue;

    public async Task<SearchAnswer> AskAsync(string question, CancellationToken ct = default)
    {
        var raw = await SendAsync(question, ct)
            ?? throw new AiUnavailableException("Сервис поиска недоступен");

        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;

            if (ResponseObject(root) is null || IsRejected(root))
                return new SearchAnswer(null, null);

            var content = ContentOf(root);
            return new SearchAnswer(
                string.IsNullOrWhiteSpace(content) ? null : content,
                FirstUsedSource(root));
        }
        catch (JsonException)
        {
            return new SearchAnswer(null, null);
        }
    }
    /// <summary>
    /// проверка флагов, которые searchApi ставит при отказе отвечать
    /// </summary>
    /// <param name="root"></param>
    /// <returns></returns>
    private static bool IsRejected(JsonElement root) =>
        Flag(root, "isAnswerRejected") || Flag(root, "isBulletAnswer") || Flag(root, "isProblematicAnswer");

    /// <summary>
    /// Один вызов с ограничением частоты и повторами. Возвращает сырой json или null
    /// </summary>
    private async Task<string?> SendAsync(string question, CancellationToken ct)
    {
        var o = opt.Value;
        var sites = o.SearchSites.Length > 0 ? o.SearchSites : new[] { "medi.ru" };

        var body = new
        {
            messages = new[] { new { role = "ROLE_USER", content = question } },
            folderId = o.FolderId,
            site = new { site = sites }
        };

        for (var attempt = 1; attempt <= 3; attempt++)
        {
            await WaitTurnAsync(ct);
            try
            {
                using var resp = await http.PostAsJsonAsync("v2/gen/search", body, ct);
                if (resp.IsSuccessStatusCode)
                    return await resp.Content.ReadAsStringAsync(ct);

                log.LogWarning("Search API вернул {Status} (попытка {N})", (int)resp.StatusCode, attempt);

                // 4xx, кроме 429, повторять бессмысленно
                if ((int)resp.StatusCode is not (>= 500 or 429))
                    break;
            }
            catch (Exception ex)
                when ((ex is HttpRequestException or TaskCanceledException) && !ct.IsCancellationRequested)
            {
                log.LogWarning("Search API недоступен (попытка {N}): {Type}", attempt, ex.GetType().Name);
            }
        }

        return null;
    }

    // 
    /// <summary>
    /// Корневой объект ответа или null. Если корень массив, берет первый элемент
    /// </summary>
    private static JsonElement? ResponseObject(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Object)
            return root;

        if (root.ValueKind == JsonValueKind.Array)
        {
            foreach (var e in root.EnumerateArray())
                if (e.ValueKind == JsonValueKind.Object)
                    return e;
        }

        return null;
    }
    /// <summary>
    /// проверяет, стоит ли флаг в ответе searchApi
    /// </summary>
    private static bool Flag(JsonElement root, string name)
    {
        if (ResponseObject(root) is not { } obj) return false;
        return obj.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;
    }

    /// <summary>
    /// достаёт текст ответа searchApi
    /// </summary>
    private static string? ContentOf(JsonElement root)
    {
        if (ResponseObject(root) is not { } obj) return null;
        return obj.TryGetProperty("message", out var m)
            && m.ValueKind == JsonValueKind.Object
            && m.TryGetProperty("content", out var c)
            && c.ValueKind == JsonValueKind.String
                ? c.GetString()
                : null;
    }

    /// <summary>
    /// первый использованный источник в ответе
    /// </summary>
    private static string? FirstUsedSource(JsonElement root)
    {
        if (ResponseObject(root) is not { } obj) return null;
        if (!obj.TryGetProperty("sources", out var sources)
            || sources.ValueKind != JsonValueKind.Array)
            return null;

        string? fallback = null;
        foreach (var s in sources.EnumerateArray())
        {
            if (s.ValueKind != JsonValueKind.Object
                || !s.TryGetProperty("url", out var u)
                || u.ValueKind != JsonValueKind.String)
                continue;

            var url = u.GetString();
            if (s.TryGetProperty("used", out var used) && used.ValueKind == JsonValueKind.True)
                return url;

            fallback ??= url;
        }
        return fallback;
    }

    /// <summary>
    /// лимит 1 запрос в секунду через семафор
    /// </summary>

    private static async Task WaitTurnAsync(CancellationToken ct)
    {
        await Gate.WaitAsync(ct);
        try
        {
            var wait = _lastCall.AddMilliseconds(1100) - DateTime.UtcNow;
            if (wait > TimeSpan.Zero)
                await Task.Delay(wait, ct);
            _lastCall = DateTime.UtcNow;
        }
        finally
        {
            Gate.Release();
        }
    }
}