using System.Security.Claims;

namespace SupportTicketSystem.Api.Extensions;

public static class UserClaimsExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(value, out var userId)
            ? userId
            : throw new UnauthorizedAccessException("User id was not found in the token.");
    }
}