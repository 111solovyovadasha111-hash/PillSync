using System.Net;
using System.Text.Json;

namespace PillSync.Api.Middleware;

/// <summary>
/// Глобальный middleware для перехвата необработанных исключений и возврата клиенту JSON с ошибкой.
/// </summary>
public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlerMiddleware> _logger;

    public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Перехватывает исключения, возникшие при обработке HTTP-запроса, и возвращает стандартизированный ответ.
    /// </summary>
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception error)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            // Логируем ошибку для себя (чтобы видеть её в консоли)
            _logger.LogError(error, "Произошла непредвиденная ошибка: {Message}", error.Message);

            // Формируем красивый ответ для клиента
            response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500

            var result = JsonSerializer.Serialize(new
            {
                error = "Внутренняя ошибка сервера. Попробуйте позже.",
                // В режиме разработки можно отдавать и детали, но для безопасности лучше скрыть
                // details = error.Message 
            });

            await response.WriteAsync(result);
        }
    }
}