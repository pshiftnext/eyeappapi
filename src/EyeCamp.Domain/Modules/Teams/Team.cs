using EyeCamp.Domain.Common;

namespace EyeCamp.Domain.Modules.Teams;

public sealed class Team : IHasUpdatedAt
{
    public const int NameMaxLength = 100;

    private Team() { }

    public Team(Guid id, Guid organizationId, string name, DateTime createdAt)
    {
        Id = id;
        OrganizationId = organizationId;
        Name = NormalizeName(name);
        IsActive = true;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }

    public string Name { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    DateTime? IHasUpdatedAt.UpdatedAt
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }

    public void Rename(string name) => Name = NormalizeName(name);

    public void Deactivate() => IsActive = false;

    private static string NormalizeName(string name)
    {
        var normalizedName = DomainGuard.RequiredText(name, nameof(name), "Team name");
        return normalizedName.Length > NameMaxLength
            ? throw new ArgumentException(
                $"Team name cannot exceed {NameMaxLength} characters.",
                nameof(name)
            )
            : normalizedName;
    }
}
