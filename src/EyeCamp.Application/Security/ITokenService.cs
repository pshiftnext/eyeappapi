using EyeCamp.Domain.Modules.Users;

namespace EyeCamp.Application.Security;

public interface ITokenService
{
    AccessToken Issue(User user);
}
