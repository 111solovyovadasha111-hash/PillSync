using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PillSync.Api.Ai.Dto;

namespace PillSync.Api.Ai;

public record SearchAnswer(string? Content, string? Source);

// Делает запрос к SearchAPI 
public class YandexGenSearchClient(
   HttpClient http,
    IOptions<YandexAiOptions> opt,
    IPairInteractionCache pairCache,
    ILogger<YandexGenSearchClient> log) : IGroundedSearchClient
{
    private static readonly SemaphoreSlim Gate = new(1, 1); // лимит - 1 запрос в сек
    private static DateTime _lastCall = DateTime.MinValue;

    public async Task<PairEvidence> CheckPairAsync(
    MedicationInput a, MedicationInput b, CancellationToken ct = default)
    {
        var key = PairKey(a, b);

        try
        {
            var cached = await pairCache.GetAsync(key, CacheVersions.Pair, ct);
            if (cached is not null)
                return cached;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning("Pair cache read failed: {Type}", ex.GetType().Name);
        }

        var result = await AskPairAsync(a, b, ct);

        // Unclear не кэшируем.
        if (result.Verdict != PairVerdict.Unclear)
        {
            var days = result.Verdict is PairVerdict.Contraindicated or PairVerdict.Caution ? 30 : 7;

            try
            {
                await pairCache.SetAsync(key, result, CacheVersions.Pair,
                    DateTime.UtcNow.AddDays(days), ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                log.LogWarning("Pair cache write failed: {Type}", ex.GetType().Name);
            }
        }

        return result;
    }

    // произвольный вопрос (для правила приёма относительно еды)
    // возвращает распаршенный SearchAnswer
    public async Task<SearchAnswer> AskAsync(string question, CancellationToken ct = default)
    {
        var raw = await SendAsync(question, ct)
        ?? throw new AiUnavailableException("Сервис поиска недоступен");

        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement.Clone();
            if (ResponseObject(root) is null
            || Flag(root, "isAnswerRejected") || Flag(root, "isBulletAnswer") || Flag(root, "isProblematicAnswer"))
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

    private async Task<PairEvidence> AskPairAsync(MedicationInput a, MedicationInput b, CancellationToken ct)
    {
        var raw = await SendAsync(Question(a, b), ct);
        return raw is null
            ? new PairEvidence(PairVerdict.Unclear, "Сервис поиска не ответил.", null)
            : Parse(raw, ReleaseFormText.Ingredient(a), ReleaseFormText.Ingredient(b));
    }

    // один вызов Search API с ограничением частоты и повторами.
    // возвращает сырой JSON или null, если все попытки неудачны.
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

    internal static PairEvidence Parse(string raw, string ingredientA, string ingredientB)
    {
        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;

            if (Flag(root, "isAnswerRejected") || Flag(root, "isBulletAnswer") || Flag(root, "isProblematicAnswer"))
                return new PairEvidence(PairVerdict.Unclear, "Сервис не смог дать надёжный ответ.", null);

            var content = ContentOf(root);
            if (string.IsNullOrWhiteSpace(content))
                return new PairEvidence(PairVerdict.Unclear, "Пустой ответ сервиса.", null);

            var source = FirstUsedSource(root);

            // оба препарата должны быть подтверждены ответом или адресом инструкции
            if (!TextMatch.IdentityConfirmed(content, source, ingredientA) ||
                !TextMatch.IdentityConfirmed(content, source, ingredientB))
                return new PairEvidence(PairVerdict.Unclear, "Источник не подтверждает оба препарата.", null);

            var (verdict, summary) = SearchAnswerParser.Classify(content);
            return new PairEvidence(verdict, summary, source);
        }
        catch (JsonException)
        {
            return new PairEvidence(PairVerdict.Unclear, "Неожиданный формат ответа сервиса.", null);
        }
    }

    // Корневой объект ответа, или null, если формата нет.
    // Если корень массив, берём первый объект.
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

    private static bool Flag(JsonElement root, string name)
    {
        if (ResponseObject(root) is not { } obj) return false;
        return obj.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;
    }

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

    // первый источник, используемый в ответе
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


    // ограничение частоты запросов через семафор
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
    private static string Question(MedicationInput a, MedicationInput b)
    {
        var nameA = string.IsNullOrWhiteSpace(a.ActiveIngredient)
    ? a.Name
    : a.ActiveIngredient;

        var nameB = string.IsNullOrWhiteSpace(b.ActiveIngredient)
            ? b.Name
            : b.ActiveIngredient;

        var question =
            $"Есть ли клинически значимое взаимодействие между препаратом " +
            $"{nameA} (форма выпуска: {ReleaseFormText.Description(a.ReleaseForm)}) " +
            $"и препаратом {nameB} (форма выпуска: {ReleaseFormText.Description(b.ReleaseForm)})? " +
            "Оцени именно указанные формы. Не переноси ограничения для других форм " +
            "или способов введения. Ответь кратко: да или нет, и в чём риск. " +
            "Укажи, противопоказано сочетание или требует осторожности. " +
            "Если для этих форм данных недостаточно, укажи это.";
        return question;
    }


    // методы для кэша
    
    private static string PairKey(MedicationInput a, MedicationInput b)
    {
        var first = $"{ReleaseFormText.Ingredient(a).ToLowerInvariant()}|{ReleaseFormText.Form(a)}";
        var second = $"{ReleaseFormText.Ingredient(b).ToLowerInvariant()}|{ReleaseFormText.Form(b)}";

        if (string.CompareOrdinal(first, second) > 0)
            (first, second) = (second, first);

        return $"{first}|{second}";
    }
}