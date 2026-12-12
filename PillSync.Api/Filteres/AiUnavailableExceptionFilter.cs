using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PillSync.Ai;

namespace PillSync.Api.Filters;

public sealed class AiUnavailableExceptionFilter(ILogger<AiUnavailableExceptionFilter> log)
    : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not AiUnavailableException ex)
            return;

        log.LogWarning(ex, "AI service unavailable");

        context.Result = new ObjectResult(new { error = AiTexts.ServiceUnavailable })
        {
            StatusCode = StatusCodes.Status502BadGateway
        };
        context.ExceptionHandled = true;
    }
}