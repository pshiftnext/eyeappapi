namespace EyeCamp.Application.Modules.Screening.Codes;

using EyeCamp.Domain.Modules.Screening;

public static class StageStatusCodes
{
    public const string Draft = "draft";
    public const string Submitted = "submitted";

    public static string Map(ScreeningStageStatus status) =>
        status switch
        {
            ScreeningStageStatus.Draft => Draft,
            ScreeningStageStatus.Submitted => Submitted,
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
        };
}
