namespace PillSync.DTO;

/// <summary>
/// Ответ на запрос проверки взаимодействий.
/// </summary>
/// <param name="Status">Статус проверки.</param>
/// <param name="Interactions">Список найденных взаимодействий.</param>
/// <param name="Message">Дополнительное сообщение (необязательно).</param>
public record InteractionsResponse(
    CheckStatus Status,
    IReadOnlyList<DrugInteraction> Interactions,
    string? Message)
{
    /// <summary>
    /// Обязательный медицинский дисклеймер.
    /// </summary>
    public string Disclaimer => ApiTexts.Disclaimer;
}