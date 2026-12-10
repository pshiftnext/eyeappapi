using EyeCamp.Application.Modules.Screening.ExaminationStage;

namespace EyeCamp.Application.Modules.Screening.Validation;

internal static class ExamAreaRules
{
    internal static bool HasUniqueAllowedAreas(
        IReadOnlyCollection<AreaFinding>? areas,
        IReadOnlyList<string> allowed
    ) =>
        areas is null
        || areas.All(item => allowed.Contains(item.Area))
            && areas.Select(item => item.Area).Distinct().Count() == areas.Count;

    internal static bool HasRequiredAreas(
        IReadOnlyCollection<AreaFinding>? areas,
        IReadOnlyList<string> required
    ) =>
        areas is not null
        && required.All(code =>
            areas.Any(item => item.Area == code && !string.IsNullOrWhiteSpace(item.Status))
        );

    internal static AreaFinding? Find(IReadOnlyCollection<AreaFinding>? areas, string code) =>
        areas?.FirstOrDefault(item => item.Area == code);
}
