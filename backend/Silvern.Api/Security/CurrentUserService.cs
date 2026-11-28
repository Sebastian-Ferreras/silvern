using System.Globalization;
using Microsoft.IdentityModel.JsonWebTokens;
using Silvern.Application.Exceptions;
using Silvern.Application.Interfaces.Security;

namespace Silvern.Api.Security;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private const string InvalidSessionMessage = "La sesión no es válida";

    public int UserId
    {
        get
        {
            var subject = httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (!int.TryParse(subject, NumberStyles.None, CultureInfo.InvariantCulture, out var userId))
            {
                throw new UnauthorizedException(InvalidSessionMessage);
            }

            return userId;
        }
    }
}
