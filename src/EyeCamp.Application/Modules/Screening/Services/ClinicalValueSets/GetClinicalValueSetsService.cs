using EyeCamp.Application.Modules.Screening.ClinicalValueSets;
using EyeCamp.Application.Modules.Screening.DTOs;

namespace EyeCamp.Application.Modules.Screening.Services.ClinicalValueSets;

public sealed class GetClinicalValueSetsService
{
    public Task<ClinicalValueSetsResponse> ExecuteAsync(CancellationToken ct) =>
        Task.FromResult(ClinicalValueSetsResponseFactory.Create());
}
