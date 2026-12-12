using Microsoft.OpenApi.Models;

namespace PillSync.Api.Extensions;

/// <summary>
/// Расширения для настройки Swagger (документации API).
/// </summary>
public static class SwaggerExtensions
{
    /// <summary>
    /// Добавляет и настраивает Swagger с поддержкой JWT-авторизации.
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <returns>Коллекция сервисов для дальнейшей настройки.</returns>
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Вставьте JWT токен (без слова Bearer)."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    new List<string>()
                }
            });
        });

        return services;
    }
}