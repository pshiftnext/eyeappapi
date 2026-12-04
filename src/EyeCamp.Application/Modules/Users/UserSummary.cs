namespace EyeCamp.Application.Modules.Users;

public sealed record UserSummary(Guid Id, string FirstName, string LastName, bool IsActive);
