namespace PillSync.Ai;

// Тексты запросов к поиску и промпт для YandexGPT (проверка продукта).
internal static class ProductPrompt
{
    public static string Question(string product, string inn, string formText) =>
        $"Можно ли употреблять {product} во время приёма препарата {inn} (форма выпуска: {formText})? " +
        "Оцени именно эту форму. Есть ли противопоказания или ограничения? " +
        "Не переноси сведения с других форм или способов введения. " +
        "Укажи, что написано в инструкции.";

    public static string User(string product, string inn, string formText, string text) =>
        $"Продукт: {product}\nПрепарат: {inn}\nФорма выпуска: {formText}\nТекст:\n{text}";
}