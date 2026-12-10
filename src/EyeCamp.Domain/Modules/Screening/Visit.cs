using EyeCamp.Domain.Common;

namespace EyeCamp.Domain.Modules.Screening;

public sealed class Visit : IHasUpdatedAt
{
    private Visit() { }

    public Visit(
        Guid id,
        Guid organizationId,
        Guid campId,
        Guid teamId,
        Guid studentId,
        string tokenLabel,
        int tokenNumber,
        int ageAtVisit,
        string classAtVisit,
        string? sectionAtVisit,
        Guid userId,
        DateTime now
    )
    {
        Id = id;
        OrganizationId = organizationId;
        CampId = campId;
        TeamId = teamId;
        StudentId = studentId;
        TokenLabel = tokenLabel;
        TokenNumber = tokenNumber;
        AgeAtVisit = ageAtVisit;
        ClassAtVisit = classAtVisit;
        SectionAtVisit = sectionAtVisit;
        CreatedByUserId = userId;
        CreatedAt = now;
        UpdatedAt = now;
        Version = 1;
    }

    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public Guid CampId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid StudentId { get; private set; }
    public string TokenLabel { get; private set; } = null!;
    public int TokenNumber { get; private set; }
    public int AgeAtVisit { get; private set; }
    public string ClassAtVisit { get; private set; } = null!;
    public string? SectionAtVisit { get; private set; }
    public int CurrentStage { get; private set; } = 1;
    public VisitStatus Status { get; private set; } = VisitStatus.InProgress;
    public Guid CreatedByUserId { get; private set; }
    public long Version { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public bool? ReferralRequired { get; private set; }
    public string? ReferralUrgency { get; private set; }
    public bool? PrescriptionIssued { get; private set; }

    DateTime? IHasUpdatedAt.UpdatedAt
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }

    public void AdvanceStage()
    {
        CurrentStage++;
        Version++;
    }

    public void AdvanceVersion() => Version++;

    public void Complete(
        DateTime completedAt,
        bool? referralRequired,
        string? referralUrgency,
        bool? prescriptionIssued
    )
    {
        if (Status != VisitStatus.InProgress || CurrentStage != 4)
            throw new InvalidOperationException(
                "Only an in-progress visit at stage 4 can be completed."
            );
        Status = VisitStatus.Completed;
        CompletedAt = completedAt;
        ReferralRequired = referralRequired;
        ReferralUrgency = referralUrgency;
        PrescriptionIssued = prescriptionIssued;
        Version++;
    }
}
