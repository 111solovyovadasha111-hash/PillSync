namespace PillSync.Ai;

internal static class MealRulePrompt
{
    /// <summary>
    /// промпт для SearchApi
    /// </summary>
    public static string Question(string inn, string formText) =>
        $"Как принимать препарат {inn} (форма выпуска: {formText}): " +
        "до еды, во время еды, после еды, натощак или независимо от приёма пищи? " +
        "Оцени именно указанную форму, не переноси правило с другой формы или способа введения. " +
        "Если правило для этой формы не подтверждается, так и укажи. " +
        "Укажи время приёма пищи.";

    /// <summary>
    /// промпт для ии
    /// </summary>
    public static string User(string inn, string formText, string text) =>
        $"Форма выпуска: {formText}\nПрепарат: {inn}\nТекст:\n{text}";
}