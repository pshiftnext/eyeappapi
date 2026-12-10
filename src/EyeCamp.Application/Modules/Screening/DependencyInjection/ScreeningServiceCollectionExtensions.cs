using EyeCamp.Application.Modules.Screening.ExaminationServices;
using EyeCamp.Application.Modules.Screening.OptometryServices;
using EyeCamp.Application.Modules.Screening.Services;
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
        services.AddScoped<GetOptometryStageService>();
        services.AddScoped<GetVisionQueueService>();
        services.AddScoped<GetDoctorQueueService>();
        services.AddScoped<ExaminationStageService>();
        return services;
    }
}
