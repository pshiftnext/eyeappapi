using EyeCamp.Domain.Common;

namespace EyeCamp.Domain.Modules.Schools;

public sealed class School : IHasUpdatedAt
{
    public const int NameMaxLength = 200;
    public const int CodeMaxLength = 50;
    public const int AddressMaxLength = 500;
    public const int ContactPersonMaxLength = 200;
    public const int ContactNumberMaxLength = 30;
    public const int EmailMaxLength = 320;

    private School() { }

    public School(
        Guid id,
        Guid organizationId,
        string name,
        string code,
        string address,
        string contactPerson,
        string contactNumber,
        string? email,
        DateTime createdAt
    )
    {
        Id = id;
        OrganizationId = organizationId;
        IsActive = true;
        Update(name, code, address, contactPerson, contactNumber, email);
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }

    public string Name { get; private set; } = null!;

    public string Code { get; private set; } = null!;

    public string Address { get; private set; } = null!;

    public string ContactPerson { get; private set; } = null!;

    public string ContactNumber { get; private set; } = null!;

    public string? Email { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    DateTime? IHasUpdatedAt.UpdatedAt
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }

    public void Update(
        string name,
        string code,
        string address,
        string contactPerson,
        string contactNumber,
        string? email
    )
    {
        if (!IsActive)
            throw new InvalidOperationException("An archived school cannot be edited.");

        Name = Normalize(name, nameof(name), NameMaxLength, "School name");
        Code = Normalize(code, nameof(code), CodeMaxLength, "School code");
        Address = Normalize(address, nameof(address), AddressMaxLength, "Address");
        ContactPerson = Normalize(
            contactPerson,
            nameof(contactPerson),
            ContactPersonMaxLength,
            "Contact person"
        );
        ContactNumber = Normalize(
            contactNumber,
            nameof(contactNumber),
            ContactNumberMaxLength,
            "Contact number"
        );
        Email = NormalizeOptionalEmail(email);
    }

    public void Archive()
    {
        if (!IsActive)
            throw new InvalidOperationException("An archived school cannot be archived again.");

        IsActive = false;
    }

    private static string Normalize(
        string value,
        string parameterName,
        int maxLength,
        string displayName
    )
    {
        var normalized = DomainGuard.RequiredText(value, parameterName, displayName);
        return normalized.Length > maxLength
            ? throw new ArgumentException(
                $"{displayName} cannot exceed {maxLength} characters.",
                parameterName
            )
            : normalized;
    }

    private static string? NormalizeOptionalEmail(string? email) =>
        string.IsNullOrWhiteSpace(email) ? null : email.Trim();
}
