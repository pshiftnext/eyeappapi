namespace EyeCamp.Application.Security.Token;

public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);
