namespace PillSync.Ai;

public interface ISearchApiClient
{
    // Бросает AiUnavailableException, если сервис недоступен после повторов.
    // Content == null: ответа нет или сервис отклонил ответ.
    Task<SearchAnswer> AskAsync(string question, CancellationToken ct = default);
}