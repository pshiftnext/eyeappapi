using EyeCamp.Domain.Common;

namespace EyeCamp.Domain.Modules.Users;

public sealed class User : IHasUpdatedAt
{
    private User() { }

    public User(
        Guid id,
        string firstName,
        string lastName,
        string username,
        string email,
        string passwordHash,
        DateTime createdAt
    )
    {
        Id = id;
        UpdateProfile(firstName, lastName, username, email);
        PasswordHash = passwordHash;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public string FirstName { get; private set; } = null!;

    public string LastName { get; private set; } = null!;

    public string Username { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    DateTime? IHasUpdatedAt.UpdatedAt
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }

    public void UpdateProfile(string firstName, string lastName, string username, string email)
    {
        FirstName = DomainGuard.RequiredText(firstName, nameof(firstName));
        LastName = DomainGuard.RequiredText(lastName, nameof(lastName));
        Username = DomainGuard.RequiredText(username, nameof(username));
        Email = DomainGuard.RequiredText(email, nameof(email));
    }

    public void Deactivate() => IsActive = false;
}
