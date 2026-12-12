namespace PillSync.Api.Extensions;

/// <summary>
/// Расширения для регистрации всех сервисов приложения в DI-контейнере.
/// </summary>
public static class AppBuilderExtensions
{
    /// <summary>
    /// Регистрирует все зависимости приложения: настройки Swagger, Identity, JWT, сервисы ИИ и бизнес-логику.
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <param name="config">Конфигурация приложения.</param>
    /// <returns>Коллекция сервисов для дальнейшей настройки.</returns>
    public static IServiceCollection AddAllAppServices(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddSwaggerConfiguration()
            .AddAppIdentity()
            .AddJwtAuthentication(config)
            .AddAiServices(config)
            .AddAppServices(config);

        return services;
    }
}