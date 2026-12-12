namespace PillSync.Ai;

public class YandexAiOptions
{
    public const string SectionName = "YandexAi";
    public bool UseGroundedInteractions { get; set; } = false; // MockYandexAiClient при false
    public string ApiKey { get; set; } = ""; // из секретов
    public string FolderId { get; set; } = "";

    public string BaseUrl { get; set; } = "https://llm.api.cloud.yandex.net/";
    public string SearchBaseUrl { get; set; } = "https://searchapi.api.cloud.yandex.net/";
    public string Model { get; set; } = "yandexgpt";
    public string ModelVersion { get; set; } = "latest";
    public double Temperature { get; set; } = 0;
    public int MaxTokens { get; set; } = 1000;
    public int TimeoutSeconds { get; set; } = 30;

    public string[] SearchSites { get; set; } = [];   // если пусто, используется medi.ru
}