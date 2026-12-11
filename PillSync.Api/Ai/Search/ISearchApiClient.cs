namespace PillSync.Api.Ai;

public sealed record SearchAnswer(string? Content, string? Source);

public interface ISearchApiClient
{
    // Бросает AiUnavailableException, если сервис недоступен после повторов.
    // Content == null: ответа нет или сервис отклонил ответ.
    Task<SearchAnswer> AskAsync(string question, CancellationToken ct = default);
}