using Microsoft.IdentityModel.JsonWebTokens;
using MyExpenses.Application.Common;

namespace MyExpenses.API.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public int UserId
    {
        get
        {
            var sub = httpContextAccessor.HttpContext?.User
                .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            return int.TryParse(sub, out var userId)
                ? userId
                : throw new UnauthorizedException("Usuario no autenticado.");
        }
    }
}