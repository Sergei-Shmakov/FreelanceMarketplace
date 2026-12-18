using System.Security.Claims;

namespace FreelancePlatform.WebApi.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var rawId = principal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(rawId, out var userId) || userId == Guid.Empty)
            throw new UnauthorizedAccessException("В токене отсутствует корректный ID пользователя.");

        return userId;
    }
}
