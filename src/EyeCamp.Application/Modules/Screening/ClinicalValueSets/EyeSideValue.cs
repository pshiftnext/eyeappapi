namespace EyeCamp.Application.Modules.Screening.ClinicalValueSets;

public sealed record EyeSideValue(string Code, string Label, bool Active, int Order)
    : ClinicalValue(Code, Label, Active, Order);

public static class EyeSideValueSet
{
    public static IReadOnlyCollection<EyeSideValue> Values { get; } =
    [
        new("od", "Right eye", true, 1),
        new("os", "Left eye", true, 2),
        new("ou", "Both eyes", true, 3),
    ];
}
