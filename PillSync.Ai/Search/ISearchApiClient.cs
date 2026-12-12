namespace PillSync.Ai;

/// <summary>
/// обращение к SearchApi
/// </summary>
public interface ISearchApiClient
{
    /// <summary>
    /// Бросает AiUnavailableException, если сервис недоступен после повторов.
    /// Content == null: ответа нет или сервис отклонил ответ.
    /// </summary>
    Task<SearchAnswer> AskAsync(string question, CancellationToken ct = default);
}