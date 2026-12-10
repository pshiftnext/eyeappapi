namespace EyeCamp.Application.Modules.Screening.ClinicalLimits;

public sealed record NumericLimit(decimal Min, decimal Max, decimal Step);

public static class ClinicalLimits
{
    public const int FundusMarkersPerEyeMax = 20;
    public static NumericLimit CupDiscRatio { get; } = new(0m, 1m, 0.05m);
    public static NumericLimit Sphere { get; } = new(-20m, 20m, 0.25m);
    public static NumericLimit Cylinder { get; } = new(-10m, 10m, 0.25m);
    public static NumericLimit Axis { get; } = new(1m, 180m, 1m);
    public static NumericLimit NearAdd { get; } = new(0.25m, 4m, 0.25m);
    public static NumericLimit WorkingDistanceCm { get; } = new(20m, 100m, 1m);
    public static NumericLimit PdMonocularMm { get; } = new(20m, 45m, 0.5m);
    public static NumericLimit PdBinocularMm { get; } = new(40m, 80m, 0.5m);
    public static NumericLimit IopMmHg { get; } = new(1m, 80m, 0m);
    public static NumericLimit CoverPrismDioptres { get; } = new(1m, 100m, 0m);
    public static NumericLimit CoverDegrees { get; } = new(1m, 90m, 0m);
    public static NumericLimit PrescriptionPrismDioptres { get; } = new(0.5m, 20m, 0.5m);
}
