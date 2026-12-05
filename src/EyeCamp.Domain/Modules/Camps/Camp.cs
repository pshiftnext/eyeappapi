using EyeCamp.Domain.Common;

namespace EyeCamp.Domain.Modules.Camps;

public sealed class Camp : IHasUpdatedAt
{
    public const int NameMaxLength = 200;
    public const int NotesMaxLength = 2000;

    private Camp() { }

    public Camp(
        Guid id,
        Guid organizationId,
        Guid schoolId,
        string name,
        DateTime startAt,
        DateTime endAt,
        string? notes,
        DateTime createdAt
    )
    {
        Id = id;
        OrganizationId = organizationId;
        SchoolId = schoolId;
        Name = NormalizeName(name);
        ValidateDateRange(startAt, endAt);
        StartAt = startAt;
        EndAt = endAt;
        Notes = NormalizeNotes(notes);
        Status = CampStatus.Scheduled;
        CreatedAt = EnsureUtc(createdAt, nameof(createdAt));
    }

    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public Guid SchoolId { get; private set; }
    public string Name { get; private set; } = null!;
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }
    public CampStatus Status { get; private set; }
    public string? Notes { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    DateTime? IHasUpdatedAt.UpdatedAt
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }

    public void Update(Guid schoolId, string name, DateTime startAt, DateTime endAt, string? notes)
    {
        EnsureStatus(CampStatus.Scheduled);
        ValidateDateRange(startAt, endAt);
        var normalizedName = NormalizeName(name);
        var normalizedNotes = NormalizeNotes(notes);
        Name = normalizedName;
        SchoolId = schoolId;
        StartAt = startAt;
        EndAt = endAt;
        Notes = normalizedNotes;
    }

    public void UpdateInProgress(string name, DateTime endAt, string? notes)
    {
        EnsureStatus(CampStatus.InProgress);
        endAt = EnsureUtc(endAt, nameof(endAt));
        if (endAt <= StartAt)
            throw new ArgumentException("End time must be after start time.", nameof(endAt));
        var normalizedName = NormalizeName(name);
        var normalizedNotes = NormalizeNotes(notes);
        Name = normalizedName;
        EndAt = endAt;
        Notes = normalizedNotes;
    }

    public void Start(DateTime startedAt)
    {
        EnsureStatus(CampStatus.Scheduled);
        StartedAt = EnsureUtc(startedAt, nameof(startedAt));
        Status = CampStatus.InProgress;
    }

    public void Cancel()
    {
        EnsureStatus(CampStatus.Scheduled);
        Status = CampStatus.Cancelled;
    }

    private void EnsureStatus(CampStatus expectedStatus)
    {
        if (Status != expectedStatus)
            throw new InvalidOperationException(
                $"Camp must be {expectedStatus} to perform this transition."
            );
    }

    private static void ValidateDateRange(DateTime startAt, DateTime endAt)
    {
        EnsureUtc(startAt, nameof(startAt));
        EnsureUtc(endAt, nameof(endAt));
        if (endAt <= startAt)
            throw new ArgumentException("End time must be after start time.", nameof(endAt));
    }

    private static DateTime EnsureUtc(DateTime value, string parameterName) =>
        value.Kind == DateTimeKind.Utc
            ? value
            : throw new ArgumentException("Date-time values must be UTC.", parameterName);

    private static string NormalizeName(string name)
    {
        var normalized = DomainGuard.RequiredText(name, nameof(name), "Camp name");
        return normalized.Length <= NameMaxLength
            ? normalized
            : throw new ArgumentException(
                $"Camp name cannot exceed {NameMaxLength} characters.",
                nameof(name)
            );
    }

    private static string? NormalizeNotes(string? notes)
    {
        var normalized = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        return normalized is null || normalized.Length <= NotesMaxLength
            ? normalized
            : throw new ArgumentException(
                $"Notes cannot exceed {NotesMaxLength} characters.",
                nameof(notes)
            );
    }
}
