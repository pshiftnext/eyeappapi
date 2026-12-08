namespace EyeCamp.Application.Modules.Screening.ClinicalValueSets;

public abstract record ClinicalValue(string Code, string Label, bool Active, int Order);
