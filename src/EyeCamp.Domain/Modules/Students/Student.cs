using EyeCamp.Domain.Common;

namespace EyeCamp.Domain.Modules.Students;

public sealed class Student : IHasUpdatedAt
{
    public const int FullNameMaxLength = 200;
    public const int ClassMaxLength = 50;
    public const int SectionMaxLength = 50;
    public const int RollNumberMaxLength = 50;
    public const int SchoolStudentIdMaxLength = 50;
    public const int DuplicateKeyMaxLength = 500;

    private Student() { }

    public Student(
        Guid id,
        Guid organizationId,
        Guid schoolId,
        string fullName,
        string @class,
        string? section,
        string? rollNumber,
        string? schoolStudentId,
        string normalizedName,
        string duplicateKey,
        DateTime createdAt
    )
    {
        Id = id;
        OrganizationId = organizationId;
        SchoolId = schoolId;
        IsActive = true;
        Version = 1;
        CreatedAt = createdAt;
        Update(
            fullName,
            @class,
            section,
            rollNumber,
            schoolStudentId,
            normalizedName,
            duplicateKey
        );
        Version = 1;
    }

    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public Guid SchoolId { get; private set; }
    public string FullName { get; private set; } = null!;
    public string Class { get; private set; } = null!;
    public string? Section { get; private set; }
    public string? RollNumber { get; private set; }
    public string? SchoolStudentId { get; private set; }
    public string NormalizedName { get; private set; } = null!;
    public string DuplicateKey { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public long Version { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    DateTime? IHasUpdatedAt.UpdatedAt
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }

    public void Update(
        string fullName,
        string @class,
        string? section,
        string? rollNumber,
        string? schoolStudentId,
        string normalizedName,
        string duplicateKey
    )
    {
        if (!IsActive)
            throw new InvalidOperationException("An archived student cannot be edited.");
        FullName = Required(fullName, nameof(fullName), FullNameMaxLength);
        Class = Required(@class, nameof(@class), ClassMaxLength);
        Section = Optional(section, nameof(section), SectionMaxLength);
        RollNumber = Optional(rollNumber, nameof(rollNumber), RollNumberMaxLength);
        SchoolStudentId = Optional(
            schoolStudentId,
            nameof(schoolStudentId),
            SchoolStudentIdMaxLength
        )
            ?.ToUpperInvariant();
        NormalizedName = Required(normalizedName, nameof(normalizedName), FullNameMaxLength);
        DuplicateKey = Required(duplicateKey, nameof(duplicateKey), DuplicateKeyMaxLength);
        Version++;
    }

    public void Archive()
    {
        if (!IsActive)
            throw new InvalidOperationException("An archived student cannot be archived again.");
        IsActive = false;
        Version++;
    }

    private static string Required(string value, string parameter, int maxLength)
    {
        var normalized = DomainGuard.RequiredText(value, parameter, parameter);
        return normalized.Length > maxLength
            ? throw new ArgumentException(
                $"{parameter} cannot exceed {maxLength} characters.",
                parameter
            )
            : normalized;
    }

    private static string? Optional(string? value, string parameter, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;
        var normalized = value.Trim();
        return normalized.Length > maxLength
            ? throw new ArgumentException(
                $"{parameter} cannot exceed {maxLength} characters.",
                parameter
            )
            : normalized;
    }
}
