using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Modules.Camps.Contracts;
using EyeCamp.Application.Modules.Camps.DTOs;
using EyeCamp.Application.Modules.Schools;
using EyeCamp.Application.Modules.Teams.Lookup;
using EyeCamp.Application.Modules.Users;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Camps;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Camps.Services;

public sealed class CampService(
    IEyeCampDbContext dbContext,
    ICurrentUser currentUser,
    ISchoolLookup schoolLookup,
    ITeamLookup teamLookup,
    IUserLookup userLookup
)
{
    public async Task<CampResponse> CreateAsync(
        CreateCampRequest request,
        CancellationToken cancellationToken
    )
    {
        var school = await FindActiveSchoolAsync(request.SchoolId, cancellationToken);
        var camp = new Camp(
            Guid.NewGuid(),
            currentUser.OrganizationId,
            school.Id,
            request.Name,
            request.StartAt,
            request.EndAt,
            request.Notes,
            DateTime.UtcNow
        );
        dbContext.Camps.Add(camp);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(camp, school);
    }

    public async Task<PagedResult<CampSummaryResponse>> ListAsync(
        int page,
        int pageSize,
        Guid? schoolId,
        string? status,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken
    )
    {
        var camps = ApplyFilters(dbContext.Camps.AsNoTracking(), schoolId, status, from, to);
        var totalCount = await camps.CountAsync(cancellationToken);
        var items = await camps
            .OrderByDescending(camp => camp.StartAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(cancellationToken);
        var schools = await schoolLookup.GetManyAsync(
            items.Select(camp => camp.SchoolId).Distinct().ToArray(),
            cancellationToken
        );
        return new PagedResult<CampSummaryResponse>(
            items.Select(camp => ToSummary(camp, FindSchool(schools, camp.SchoolId))).ToArray(),
            page,
            pageSize,
            totalCount
        );
    }

    public async Task<CampResponse> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var camp = await FindCampAsync(id, cancellationToken);
        return ToResponse(camp, await FindSchoolAsync(camp.SchoolId, cancellationToken));
    }

    public async Task<CampResponse> UpdateAsync(
        Guid id,
        UpdateCampRequest request,
        CancellationToken cancellationToken
    )
    {
        var camp = await FindCampForUpdateAsync(id, cancellationToken);
        var windowChanged = camp.StartAt != request.StartAt || camp.EndAt != request.EndAt;
        var school = await UpdateCampFieldsAsync(camp, request, cancellationToken);
        if (windowChanged && CampStatusSets.Live.Contains(camp.Status))
            await EnsureAssignedTeamsAvailableAsync(camp, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        school ??= await FindSchoolAsync(camp.SchoolId, cancellationToken);
        return ToResponse(camp, school);
    }

    public async Task<CampResponse> StartAsync(Guid id, CancellationToken cancellationToken)
    {
        var camp = await FindCampForUpdateAsync(id, cancellationToken);
        EnsureScheduled(camp);
        await CampStaffing.EnsureReadyToStartAsync(
            new CampStaffingDependencies(dbContext, teamLookup, userLookup),
            new CampReadinessRequest(camp.Id),
            cancellationToken
        );
        camp.Start(DateTime.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(camp, await FindSchoolAsync(camp.SchoolId, cancellationToken));
    }

    private async Task EnsureAssignedTeamsAvailableAsync(
        Camp camp,
        CancellationToken cancellationToken
    )
    {
        var teamIds = await dbContext
            .CampTeams.AsNoTracking()
            .Where(item => item.CampId == camp.Id && item.UnassignedAt == null)
            .Select(item => item.TeamId)
            .ToArrayAsync(cancellationToken);
        var members = await teamLookup.GetCurrentMemberIdsAsync(teamIds, cancellationToken);
        var window = new CampWindow(camp.StartAt, camp.EndAt);
        foreach (var teamId in teamIds)
        {
            await CampAvailability.EnsureTeamAvailableAsync(
                dbContext,
                new TeamAvailabilityRequest(teamId, window, camp.Id),
                cancellationToken
            );
            await CampAvailability.EnsureUsersAvailableAsync(
                dbContext,
                teamLookup,
                new UserAvailabilityRequest(members.GetValueOrDefault(teamId, []), window, teamId),
                cancellationToken
            );
        }
    }

    public async Task<CampResponse> CancelAsync(Guid id, CancellationToken cancellationToken)
    {
        var camp = await FindCampForUpdateAsync(id, cancellationToken);
        EnsureScheduled(camp);
        camp.Cancel();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(camp, await FindSchoolAsync(camp.SchoolId, cancellationToken));
    }

    private IQueryable<Camp> ApplyFilters(
        IQueryable<Camp> camps,
        Guid? schoolId,
        string? status,
        DateTime? from,
        DateTime? to
    )
    {
        camps = camps.Where(camp => camp.OrganizationId == currentUser.OrganizationId);
        if (schoolId.HasValue)
            camps = camps.Where(camp => camp.SchoolId == schoolId.Value);
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!CampStatusCodes.TryParse(status, out var parsedStatus))
                throw CampExceptions.InvalidStatus();
            camps = camps.Where(camp => camp.Status == parsedStatus);
        }
        if (from.HasValue)
            camps = camps.Where(camp => camp.EndAt >= from.Value);
        if (to.HasValue)
            camps = camps.Where(camp => camp.StartAt <= to.Value);
        return camps;
    }

    private async Task<SchoolReference?> UpdateCampFieldsAsync(
        Camp camp,
        UpdateCampRequest request,
        CancellationToken cancellationToken
    )
    {
        if (camp.Status == CampStatus.Scheduled)
        {
            var school =
                camp.SchoolId == request.SchoolId
                    ? null
                    : await FindActiveSchoolAsync(request.SchoolId, cancellationToken);
            camp.Update(
                request.SchoolId,
                request.Name,
                request.StartAt,
                request.EndAt,
                request.Notes
            );
            return school;
        }
        if (camp.Status != CampStatus.InProgress)
            throw CampExceptions.InvalidStatus();
        if (camp.SchoolId != request.SchoolId || camp.StartAt != request.StartAt)
            throw CampExceptions.FieldNotEditable();
        camp.UpdateInProgress(request.Name, request.EndAt, request.Notes);
        return null;
    }

    private async Task<SchoolReference> FindActiveSchoolAsync(
        Guid schoolId,
        CancellationToken cancellationToken
    )
    {
        var school = await schoolLookup.GetAsync(schoolId, cancellationToken)
            ?? throw CampExceptions.SchoolNotFound();
        return school.IsActive ? school : throw CampExceptions.SchoolArchived();
    }

    private async Task<SchoolReference> FindSchoolAsync(
        Guid schoolId,
        CancellationToken cancellationToken
    ) =>
        await schoolLookup.GetAsync(schoolId, cancellationToken)
        ?? throw CampExceptions.SchoolNotFound();

    private async Task<Camp> FindCampAsync(Guid id, CancellationToken cancellationToken) =>
        await dbContext
            .Camps.AsNoTracking()
            .FirstOrDefaultAsync(
                camp => camp.Id == id && camp.OrganizationId == currentUser.OrganizationId,
                cancellationToken
            )
        ?? throw CampExceptions.NotFound();

    private async Task<Camp> FindCampForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
        await dbContext.Camps.FirstOrDefaultAsync(
            camp => camp.Id == id && camp.OrganizationId == currentUser.OrganizationId,
            cancellationToken
        ) ?? throw CampExceptions.NotFound();

    private static void EnsureScheduled(Camp camp)
    {
        if (camp.Status != CampStatus.Scheduled)
            throw CampExceptions.InvalidStatus();
    }

    private static SchoolReference FindSchool(
        IReadOnlyDictionary<Guid, SchoolReference> schools,
        Guid schoolId
    ) =>
        schools.TryGetValue(schoolId, out var school)
            ? school
            : throw CampExceptions.SchoolNotFound();

    private static CampResponse ToResponse(Camp camp, SchoolReference school) =>
        new(
            camp.Id,
            camp.OrganizationId,
            camp.SchoolId,
            school.Name,
            school.Code,
            camp.Name,
            camp.StartAt,
            camp.EndAt,
            CampStatusCodes.Get(camp.Status),
            camp.Notes,
            camp.StartedAt,
            camp.CreatedAt,
            camp.UpdatedAt
        );

    private static CampSummaryResponse ToSummary(Camp camp, SchoolReference school) =>
        new(
            camp.Id,
            camp.SchoolId,
            school.Name,
            school.Code,
            camp.Name,
            camp.StartAt,
            camp.EndAt,
            CampStatusCodes.Get(camp.Status),
            camp.StartedAt
        );
}
