namespace EyeCamp.Application.Modules.Screening;

public sealed record RegistrationComplaint(string Code);

public sealed record RegistrationStageData(
    bool Nad = false,
    IReadOnlyCollection<RegistrationComplaint>? Complaints = null,
    string? OtherText = null,
    string? EyeAffected = null,
    string? Duration = null,
    string? Notes = null,
    string? HistoryNotes = null
);
