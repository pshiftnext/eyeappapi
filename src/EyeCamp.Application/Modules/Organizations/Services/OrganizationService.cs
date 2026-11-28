using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Organizations.DTOs;
using EyeCamp.Application.Persistence;
using EyeCamp.Domain.Modules.Organizations;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Organizations.Services;

public sealed class OrganizationService(IEyeCampDbContext dbContext)
{
    public async Task<OrganizationResponse> CreateAsync(
        CreateOrganizationRequest request,
        CancellationToken cancellationToken
    )
    {
        if (await dbContext.Organizations.AnyAsync(cancellationToken))
        {
            throw new BusinessConflictException(
                "organization.exists",
                "An organization already exists. Only one organization is supported."
            );
        }

        var organization = new Organization(Guid.NewGuid(), request.Name);
        dbContext.Organizations.Add(organization);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new OrganizationResponse(organization.Id, organization.Name);
    }

    public async Task<OrganizationResponse> GetAsync(CancellationToken cancellationToken)
    {
        var organization = await dbContext
            .Organizations.AsNoTracking()
            .Select(organization => new OrganizationResponse(organization.Id, organization.Name))
            .FirstOrDefaultAsync(cancellationToken);

        return organization
            ?? throw new BusinessNotFoundException(
                "organization.not_found",
                "The organization was not found."
            );
    }

    public async Task<OrganizationResponse> UpdateAsync(
        Guid id,
        UpdateOrganizationRequest request,
        CancellationToken cancellationToken
    )
    {
        var organization = await dbContext.Organizations.FindAsync([id], cancellationToken);
        if (organization is null)
        {
            throw new BusinessNotFoundException(
                "organization.not_found",
                "The organization was not found."
            );
        }

        organization.Rename(request.Name);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new OrganizationResponse(organization.Id, organization.Name);
    }
}
