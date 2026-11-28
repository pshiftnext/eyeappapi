namespace EyeCamp.Application.Security;

public interface IPasswordHashService
{
    string Hash(string password);
}
