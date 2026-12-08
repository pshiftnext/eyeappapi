namespace EyeCamp.Application.Modules.Screening.ClinicalValueSets;

public sealed record ChiefComplaintValue(string Code, string Label, bool Active, int Order)
    : ClinicalValue(Code, Label, Active, Order);

public static class ChiefComplaintValueSet
{
    public static IReadOnlyCollection<ChiefComplaintValue> Values { get; } =
    [
        new("blurred_distance_vision", "Blurred distance vision", true, 1),
        new("blurred_near_vision", "Blurred near vision", true, 2),
        new("headache", "Headache", true, 3),
        new("eye_strain", "Eye strain", true, 4),
        new("watering", "Watering", true, 5),
        new("redness", "Redness", true, 6),
        new("itching", "Itching", true, 7),
        new("eye_pain", "Eye pain", true, 8),
        new("squint", "Squint", true, 9),
        new("difficulty_seeing_classroom_board", "Difficulty seeing classroom board", true, 10),
        new("other", "Other", true, 11),
    ];
}
