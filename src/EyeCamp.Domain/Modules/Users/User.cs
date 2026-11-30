using EyeCamp.Domain.Common;
using EyeCamp.Domain.Modules.Organizations;

namespace EyeCamp.Domain.Modules.Users;

public sealed class User : IHasUpdatedAt
{
    private readonly List<UserRole> _roles = [];

    private User() { }

    public User(
        Guid id,
        Guid organizationId,
        string firstName,
        string lastName,
        string username,
        string email,
        string passwordHash,
        IEnumerable<RoleName> roles,
        DateTime createdAt
    )
    {
        Id = id;
        OrganizationId = organizationId;
        UpdateProfile(firstName, lastName, username, email);
        PasswordHash = passwordHash;
        SetRoles(roles, createdAt);
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }

    public Organization Organization { get; private set; } = null!;

    public IReadOnlyCollection<UserRole> Roles => _roles;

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

    public void SetRoles(IEnumerable<RoleName> roles, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(roles);
        var distinctRoles = roles.Distinct().ToArray();
        if (distinctRoles.Length == 0)
        {
            throw new ArgumentException("A user must have at least one role.", nameof(roles));
        }

        _roles.Clear();
        _roles.AddRange(distinctRoles.Select(role => new UserRole(Id, role, now)));
    }
}
