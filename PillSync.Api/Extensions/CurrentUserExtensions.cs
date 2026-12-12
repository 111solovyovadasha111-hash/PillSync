using System.Security.Claims;

namespace PillSync.Api.Extensions;

public static class CurrentUserExtensions
{
    /// <summary>
    /// UserId берётся только из JWT
    /// </summary>
    public static string? GetUserId(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.NameIdentifier);
}