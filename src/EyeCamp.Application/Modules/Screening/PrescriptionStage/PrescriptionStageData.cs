using EyeCamp.Application.Modules.Screening.OptometryStage;

namespace EyeCamp.Application.Modules.Screening.PrescriptionStage;

public sealed record PrescriptionStageData(
    bool? PrescriptionIssued = null,
    EyePair<FinalRxEyeData?>? FinalRx = null,
    PupillaryDistanceData? PupillaryDistance = null,
    string? PrescriptionType = null,
    string? PrescriptionTypeOtherNotes = null,
    string? WearingInstruction = null,
    string? Advice = null,
    string? Remarks = null,
    ReferralDetailsData? Referral = null,
    bool MatchesOptometry = false,
    int SchemaVersion = 1
);

public sealed record FinalRxEyeData(
    decimal? Sphere = null,
    decimal? Cylinder = null,
    int? Axis = null,
    decimal? NearAdd = null,
    VisualAcuityEntry? DistanceVa = null,
    NearVisionEntry? NearVa = null,
    decimal? PrismDioptres = null,
    string? Base = null
);

public sealed record ReferralDetailsData(
    string? Facility = null,
    string? Specialty = null,
    string? Notes = null
);
