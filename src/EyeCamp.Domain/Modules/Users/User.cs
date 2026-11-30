using EyeCamp.Domain.Common;
using EyeCamp.Domain.Modules.Organizations;

namespace EyeCamp.Domain.Modules.Users;

public sealed class User : IHasUpdatedAt
{
    private User() { }

    public User(
        Guid id,
        Guid organizationId,
        string firstName,
        string lastName,
        string username,
        string email,
        string passwordHash,
        DateTime createdAt
    )
    {
        Id = id;
        OrganizationId = organizationId;
        UpdateProfile(firstName, lastName, username, email);
        PasswordHash = passwordHash;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }

    public Organization Organization { get; private set; } = null!;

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
