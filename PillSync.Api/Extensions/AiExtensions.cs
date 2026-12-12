using Microsoft.Extensions.Options;
using PillSync.Ai;
using PillSync.Data.Repositories.Cache;
using System.Net.Http.Headers;

namespace PillSync.Api.Extensions;

/// <summary>
/// Расширения для настройки сервисов искусственного интеллекта (YandexGPT, поиск, кэши).
/// </summary>
public static class AiExtensions
{
    /// <summary>
    /// Регистрирует клиенты ИИ, кэши и правила проверки взаимодействий.
    /// </summary>
    public static IServiceCollection AddAiServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<YandexAiOptions>()
            .BindConfiguration(YandexAiOptions.SectionName)
            .Validate(o => !string.IsNullOrWhiteSpace(o.ApiKey), "YandexAi:ApiKey обязателен.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.FolderId), "YandexAi:FolderId обязателен.")
            .ValidateOnStart();

        services.AddScoped<IPairInteractionCache, PairInteractionCacheRepository>();
        services.AddScoped<IMealRuleCache, MealRuleCacheRepository>();
        services.AddScoped<IProductInteractionCache, ProductInteractionCacheRepository>();

        services.AddHttpClient<ILlmCompletion, YandexFoundationModelsClient>((sp, http) =>
        {
            var o = sp.GetRequiredService<IOptions<YandexAiOptions>>().Value;
            http.BaseAddress = new Uri(o.BaseUrl.TrimEnd('/') + "/");
            http.Timeout = TimeSpan.FromSeconds(o.TimeoutSeconds);
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Api-Key", o.ApiKey);
            http.DefaultRequestHeaders.Add("x-folder-id", o.FolderId);
        });

        services.AddHttpClient<ISearchApiClient, SearchApiClient>((sp, http) =>
        {
            var o = sp.GetRequiredService<IOptions<YandexAiOptions>>().Value;
            http.BaseAddress = new Uri(o.SearchBaseUrl.TrimEnd('/') + "/");
            http.Timeout = TimeSpan.FromSeconds(o.TimeoutSeconds);
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Api-Key", o.ApiKey);
        });

        services.AddScoped<IPairInteractionChecker, PairInteractionChecker>();
        services.AddScoped<IMealRelationResolver, SearchMealRelationResolver>();
        services.AddScoped<IProductCheckService, ProductCheckService>();
        services.AddScoped<GroundedInteractionChecker>();
        services.AddScoped<MockInteractionChecker>();

        services.AddScoped<IInteractionChecker>(sp =>
            sp.GetRequiredService<IOptions<YandexAiOptions>>().Value.UseGroundedInteractions
                ? sp.GetRequiredService<GroundedInteractionChecker>()
                : sp.GetRequiredService<MockInteractionChecker>());

        return services;
    }
}