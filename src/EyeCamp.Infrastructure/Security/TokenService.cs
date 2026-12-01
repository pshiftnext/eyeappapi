using System.Text;
using EyeCamp.Application.Modules.Users.Roles;
using EyeCamp.Application.Security.Token;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace EyeCamp.Infrastructure.Security;

public sealed class TokenService(JwtOptions options) : ITokenService
{
    public AccessToken Issue(Domain.Modules.Users.User user)
    {
        var issuedAtUtc = DateTime.UtcNow;
        var expiresAtUtc = issuedAtUtc.AddMinutes(options.AccessTokenLifetimeMinutes);
        var claims = new Dictionary<string, object>
        {
            [AuthClaimTypes.UserId] = user.Id.ToString(),
            [AuthClaimTypes.OrganizationId] = user.OrganizationId.ToString(),
            [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N"),
            [AuthClaimTypes.Role] = user
                .Roles.Select(userRole => RoleCodes.Get(userRole.Role))
                .ToArray(),
        };

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = options.Issuer,
            Audience = options.Audience,
            IssuedAt = issuedAtUtc,
            NotBefore = issuedAtUtc,
            Expires = expiresAtUtc,
            Claims = claims,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
                SecurityAlgorithms.HmacSha256
            ),
        };
        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expiresAtUtc);
    }
}
