using EyeCamp.Domain.Common;

namespace EyeCamp.Domain.Modules.Organizations;

public sealed class Organization
{
    private Organization() { }

    public Organization(Guid id, string name)
    {
        Id = id;
        Rename(name);
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public void Rename(string name)
    {
        Name = DomainGuard.RequiredText(name, nameof(name), "Organization name");
    }
}
