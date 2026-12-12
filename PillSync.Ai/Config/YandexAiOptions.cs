namespace PillSync.Ai;

public class YandexAiOptions
{
    public const string SectionName = "YandexAi";
    /// <summary>
    /// заглушка при false
    /// </summary>
    public bool UseGroundedInteractions { get; set; } = false;
    /// <summary>
    /// из секретов
    /// </summary>
    public string ApiKey { get; set; } = "";
    /// <summary>
    /// из секретов
    /// </summary>
    public string FolderId { get; set; } = "";

    public string BaseUrl { get; set; } = "https://llm.api.cloud.yandex.net/";
    public string SearchBaseUrl { get; set; } = "https://searchapi.api.cloud.yandex.net/";
    public string Model { get; set; } = "yandexgpt";
    public string ModelVersion { get; set; } = "latest";
    public double Temperature { get; set; } = 0;
    public int MaxTokens { get; set; } = 1000;
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// если пусто, используется medi.ru
    /// </summary>
    public string[] SearchSites { get; set; } = [];
}