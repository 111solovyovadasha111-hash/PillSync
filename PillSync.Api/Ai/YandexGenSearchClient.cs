using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PillSync.Api.Ai.Dto;

namespace PillSync.Api.Ai;

public interface IGroundedSearchClient
{
    Task<PairEvidence> CheckPairAsync(MedicationInput a, MedicationInput b, CancellationToken ct = default);
    Task<SearchAnswer> AskAsync(string question, CancellationToken ct = default);
}

public record SearchAnswer(string? Content, string? Source);

public class YandexGenSearchClient(
    HttpClient http, IOptions<YandexAiOptions> opt, IMemoryCache cache,
    ILogger<YandexGenSearchClient> log) : IGroundedSearchClient
{
    // Лимит сервиса - один запрос в секунду
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static DateTime _lastCall = DateTime.MinValue;

    public async Task<PairEvidence> CheckPairAsync(MedicationInput a, MedicationInput b, CancellationToken ct = default)
    {
        var key = "pair:" + string.Join("|", new[] { Id(a), Id(b) }.Order());
        if (cache.TryGetValue(key, out PairEvidence? hit) && hit is not null) return hit; // взаимодействие есть в кэше

        var result = await AskAsync(a, b, ct);
        if (result.Verdict != PairVerdict.Unclear)  // сбои и «неясно» не кэшируем
            cache.Set(key, result, TimeSpan.FromHours(24));
        return result;
    }

    public async Task<SearchAnswer> AskAsync(string question, CancellationToken ct = default)
    {
        var raw = await SendAsync(question, ct);
        if (raw is null) return new SearchAnswer(null, null);

        using var doc = JsonDocument.Parse(raw);
        var root = doc.RootElement;
        if (root.TryGetProperty("isAnswerRejected", out var r) && r.ValueKind == JsonValueKind.True)
            return new SearchAnswer(null, null);

        var content = root.TryGetProperty("message", out var m) && m.TryGetProperty("content", out var c)
            ? c.GetString() : null;
        return new SearchAnswer(string.IsNullOrWhiteSpace(content) ? null : content, FirstUsedSource(root));
    }

    internal static PairEvidence Parse(string raw)
    {
        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            bool Flag(string n) => root.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.True;

            if (Flag("isAnswerRejected") || Flag("isBulletAnswer") || Flag("isProblematicAnswer"))
                return new(PairVerdict.Unclear, "Сервис не смог дать надёжный ответ.", null);

            var content = root.TryGetProperty("message", out var m) && m.TryGetProperty("content", out var c)
                ? c.GetString() : null;
            if (string.IsNullOrWhiteSpace(content))
                return new(PairVerdict.Unclear, "Пустой ответ сервиса.", null);

            var (verdict, summary) = SearchAnswerParser.Classify(content);

            string? source = null;
            if (root.TryGetProperty("sources", out var s) && s.ValueKind == JsonValueKind.Array)
                foreach (var item in s.EnumerateArray())
                    if (item.TryGetProperty("used", out var u) && u.ValueKind == JsonValueKind.True &&
                        item.TryGetProperty("url", out var url))
                    { source = url.GetString(); break; }

            return new(verdict, summary, source);
        }
        catch (JsonException)
        {
            return new(PairVerdict.Unclear, "Неожиданный формат ответа сервиса.", null);
        }
    }

    private static async Task WaitTurnAsync(CancellationToken ct)
    {
        await Gate.WaitAsync(ct);
        try
        {
            var wait = _lastCall.AddMilliseconds(1100) - DateTime.UtcNow;
            if (wait > TimeSpan.Zero) await Task.Delay(wait, ct);
            _lastCall = DateTime.UtcNow;
        }
        finally { Gate.Release(); }
    }

    private static string Clean(string? s)
    {
        var t = string.Join(" ", (s ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return t.Length > 80 ? t[..80] : t;
    }
    private static string Id(MedicationInput m) =>
        (string.IsNullOrWhiteSpace(m.ActiveIngredient) ? m.Name : m.ActiveIngredient).Trim().ToLowerInvariant();

    private static string Label(MedicationInput m) =>
        string.IsNullOrWhiteSpace(m.ActiveIngredient) ||
        string.Equals(m.ActiveIngredient, m.Name, StringComparison.OrdinalIgnoreCase)
            ? Clean(m.Name) : $"{Clean(m.Name)} ({Clean(m.ActiveIngredient)})";

    private static string Question(MedicationInput a, MedicationInput b) =>
        $"Есть ли клинически значимое взаимодействие между препаратами {Label(a)} и {Label(b)} ? " +
        "Ответь кратко: да или нет, и в чём риск. Укажи, противопоказано сочетание или требует осторожности.";
}