using Microsoft.Extensions.Options;
using PillSync.Api.Ai;
using PillSync.Api.Ai.Search;
using System.Text.Json;

public sealed class SearchApiClient(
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

    private static bool IsRejected(JsonElement root) =>
        Flag(root, "isAnswerRejected") || Flag(root, "isBulletAnswer") || Flag(root, "isProblematicAnswer");

    // SendAsync, WaitTurnAsync, ResponseObject, Flag, ContentOf, FirstUsedSource
    // переносятся без изменений.
}