using EyeCamp.Application.Modules.Screening.Services;
using EyeCamp.Application.Modules.Screening.Services.Camp;
using EyeCamp.Application.Modules.Screening.Services.ClinicalValueSets;
using EyeCamp.Application.Modules.Screening.Services.ExaminationStage;
using EyeCamp.Application.Modules.Screening.Services.OptometryStage;
using EyeCamp.Application.Modules.Screening.Services.PrescriptionStage;
using EyeCamp.Application.Modules.Screening.Services.Registration;
using EyeCamp.Application.Modules.Screening.Services.Visits;
using Microsoft.Extensions.DependencyInjection;

namespace EyeCamp.Application.Modules.Screening.DependencyInjection;

public static class ScreeningServiceCollectionExtensions
{
    public static IServiceCollection AddScreening(this IServiceCollection services)
    {
        services.AddScoped<AssignedCampService>();
        services.AddScoped<CampStudentService>();
        services.AddScoped<StartVisitService>();
        services.AddScoped<VisitService>();
        services.AddScoped<RegistrationStageService>();
        services.AddScoped<GetClinicalValueSetsService>();
        services.AddScoped<OptometryStageService>();
        services.AddScoped<OptometryQueueService>();
        services.AddScoped<ExaminationStageService>();
        services.AddScoped<ExaminationQueueService>();
        services.AddScoped<PrescriptionStageService>();
        return services;
    }
}
