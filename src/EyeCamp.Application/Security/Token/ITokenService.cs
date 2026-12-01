using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Security.Token;

public interface ITokenService
{
    AccessToken Issue(User user);
}
