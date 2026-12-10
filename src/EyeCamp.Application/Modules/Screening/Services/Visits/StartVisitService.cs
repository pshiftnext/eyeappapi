using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Camps;
using EyeCamp.Application.Modules.Screening.Codes;
using EyeCamp.Application.Modules.Screening.DTOs;
using EyeCamp.Application.Modules.Screening.Utils;
using EyeCamp.Application.Modules.Students;
using EyeCamp.Application.Modules.Teams.Scope;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Screening;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Screening.Services.Visits;

public sealed class StartVisitService(
    IEyeCampDbContext db,
    ICampLookup camps,
    IStudentDirectory students,
    ITeamScope scope,
    ICurrentUser user
)
{
    public async Task<DTOs.VisitResponse> ExecuteAsync(
        StartVisitRequest request,
        CancellationToken ct
    )
    {
        ValidateSnapshot(request);
        var context = await camps.GetAssignedCampAsync(request.CampId, scope.TeamIds, ct);
        if (context is null || !context.IsInProgress)
            throw ScreeningExceptions.CampNotAvailable();
        var student = await students.GetAsync(request.StudentId, ct);
        if (student is null || !student.IsActive || student.SchoolId != context.SchoolId)
            throw ScreeningExceptions.StudentNotFound();
        for (var attempt = 0; attempt <= ScreeningLimits.MaximumTokenRetries; attempt++)
        {
            var number =
                (
                    await db
                        .Visits.Where(item =>
                            item.CampId == context.CampId && item.TeamId == context.TeamId
                        )
                        .Select(item => (int?)item.TokenNumber)
                        .MaxAsync(ct)
                    ?? 0
                ) + 1;
            var now = DateTime.UtcNow;
            var visit = new Visit(
                Guid.CreateVersion7(),
                user.OrganizationId,
                context.CampId,
                context.TeamId,
                student.Id,
                context.TokenLabel,
                number,
                request.AgeAtVisit,
                request.ClassAtVisit,
                request.SectionAtVisit,
                user.UserId,
                now
            );
            var stage = new VisitStage(
                Guid.CreateVersion7(),
                visit.Id,
                visit.CampId,
                visit.TeamId,
                1,
                now
            );
            var createdEvent = new VisitEvent(
                Guid.CreateVersion7(),
                visit.Id,
                visit.CampId,
                visit.TeamId,
                VisitEventType.VisitCreated,
                1,
                user.UserId,
                now
            );
            db.Visits.Add(visit);
            db.VisitStages.Add(stage);
            db.VisitEvents.Add(createdEvent);
            try
            {
                await db.SaveChangesAsync(ct);
                return Map(visit, student.FullName);
            }
            catch (UniqueConstraintViolationException exception)
                when (exception.ConstraintName == "UX_Visits_Camp_Team_TokenNumber")
            {
                db.Visits.Remove(visit);
                db.VisitStages.Remove(stage);
                db.VisitEvents.Remove(createdEvent);
            }
        }
        throw ScreeningExceptions.TokenUnavailable();
    }

    private static void ValidateSnapshot(StartVisitRequest request)
    {
        if (
            request.AgeAtVisit is < ScreeningLimits.MinimumAge or > ScreeningLimits.MaximumAge
            || string.IsNullOrWhiteSpace(request.ClassAtVisit)
            || request.ClassAtVisit.Length > 50
            || request.SectionAtVisit?.Length > 50
        )
            throw new ValidationException("The visit snapshot is invalid.");
    }

    internal static DTOs.VisitResponse Map(Visit visit, string name) =>
        new(
            visit.Id,
            visit.StudentId,
            name,
            visit.CampId,
            visit.TokenLabel,
            visit.TokenNumber,
            TokenFormatter.Format(visit.TokenLabel, visit.TokenNumber),
            visit.AgeAtVisit,
            visit.ClassAtVisit,
            visit.SectionAtVisit,
            visit.CurrentStage,
            VisitStatusCodes.Map(visit.Status),
            visit.Version,
            visit.CompletedAt
        );
}
