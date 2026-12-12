using PillSync.Api.Middleware;

namespace PillSync.Api.Extensions;

/// <summary>
/// Расширения для настройки конвейера обработки HTTP-запросов (Middleware Pipeline).
/// </summary>
public static class AppPipelineExtensions
{
    /// <summary>
    /// Настраивает полный конвейер обработки запросов.
    /// </summary>
    /// <remarks>
    /// ВАЖНО: Порядок вызовов middleware строго регламентирован ASP.NET Core.
    /// 1. ErrorHandlerMiddleware должен быть первым, чтобы перехватывать все исключения.
    /// 2. Swagger доступен только в режиме разработки.
    /// 3. CORS должен идти ДО аутентификации, иначе браузер заблокирует ответы 401/403.
    /// 4. Аутентификация (проверка JWT) должна идти ДО авторизации (сначала "кто ты", потом "можно ли тебе").
    /// 5. Роутинг к контроллерам и Health Check выполняются в конце.
    /// </remarks>
    /// <param name="app">Экземпляр веб-приложения.</param>
    /// <returns>Настроенный экземпляр <see cref="WebApplication"/>.</returns>
    public static WebApplication UseAppPipeline(this WebApplication app)
    {
        app.UseMiddleware<ErrorHandlerMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }
}