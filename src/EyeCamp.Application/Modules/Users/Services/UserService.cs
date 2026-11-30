using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Users.DTOs;
using EyeCamp.Application.Modules.Users.Roles;
using EyeCamp.Application.Persistence;
using EyeCamp.Application.Security;
using EyeCamp.Domain.Modules.Users;
using Microsoft.EntityFrameworkCore;

namespace EyeCamp.Application.Modules.Users.Services;

public sealed class UserService(
    IEyeCampDbContext dbContext,
    IPasswordHashService passwordHashService
)
{
    public async Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        var username = request.Username.Trim();
        if (await dbContext.Users.AnyAsync(user => user.Username == username, cancellationToken))
        {
            throw UserExceptions.UsernameConflict();
        }
        // CURRENTLY DIRECTLY ACCESSED ORGANIZATION WILL BE FIXED LATER
        var organizationId = await dbContext
            .Organizations.Select(organization => organization.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (organizationId == Guid.Empty)
        {
            throw new BusinessNotFoundException(
                "organization.not_found",
                "The organization was not found."
            );
        }

        var user = new User(
            Guid.NewGuid(),
            organizationId,
            request.FirstName,
            request.LastName,
            username,
            request.Email,
            passwordHashService.Hash(request.Password),
            RoleMapping.ParseAll(request.Roles),
            DateTime.UtcNow
        );

        dbContext.Users.Add(user);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == UserConstraintNames.UsernameUniqueIndex)
        {
            throw UserExceptions.UsernameConflict();
        }
        return ToResponse(user);
    }

    public async Task<PagedResult<UserResponse>> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        var users = dbContext.Users.Include(user => user.Roles).AsNoTracking();
        var totalCount = await users.CountAsync(cancellationToken);
        var items = await users
            .OrderBy(user => user.Username)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<UserResponse>(
            items.Select(ToResponse).ToArray(),
            page,
            pageSize,
            totalCount
        );
    }

    public async Task<UserResponse> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await dbContext
            .Users.Include(user => user.Roles)
            .AsNoTracking()
            .Where(user => user.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        return user is null ? throw UserExceptions.UserNotFound() : ToResponse(user);
    }

    public async Task<UserResponse> UpdateAsync(
        Guid id,
        UpdateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        var user = await dbContext
            .Users.Include(existing => existing.Roles)
            .FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken);
        if (user is null)
        {
            throw UserExceptions.UserNotFound();
        }

        var username = request.Username.Trim();
        if (
            await dbContext.Users.AnyAsync(
                existing => existing.Id != id && existing.Username == username,
                cancellationToken
            )
        )
        {
            throw UserExceptions.UsernameConflict();
        }

        user.UpdateProfile(request.FirstName, request.LastName, username, request.Email);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException exception)
            when (exception.ConstraintName == UserConstraintNames.UsernameUniqueIndex)
        {
            throw UserExceptions.UsernameConflict();
        }
        return ToResponse(user);
    }

    public async Task<UserResponse> UpdateRolesAsync(
        Guid id,
        UpdateUserRolesRequest request,
        CancellationToken cancellationToken
    )
    {
        var user = await dbContext
            .Users.Include(existing => existing.Roles)
            .FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken);
        if (user is null)
        {
            throw UserExceptions.UserNotFound();
        }

        var roles = RoleMapping.ParseAll(request.Roles);
        if (
            IsActiveOrganizationAdministrator(user)
            && !roles.Contains(RoleName.OrganizationAdministrator)
            && !await HasAnotherActiveOrganizationAdministratorAsync(id, cancellationToken)
        )
        {
            throw UserExceptions.LastOrganizationAdministrator();
        }

        user.SetRoles(roles, DateTime.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(user);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await dbContext
            .Users.Include(existing => existing.Roles)
            .FirstOrDefaultAsync(existing => existing.Id == id, cancellationToken);
        if (user is null)
        {
            throw UserExceptions.UserNotFound();
        }

        if (
            IsActiveOrganizationAdministrator(user)
            && !await HasAnotherActiveOrganizationAdministratorAsync(id, cancellationToken)
        )
        {
            throw UserExceptions.LastOrganizationAdministrator();
        }

        user.Deactivate();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> HasAnotherActiveOrganizationAdministratorAsync(
        Guid userId,
        CancellationToken cancellationToken
    ) =>
        await dbContext
            .Users.AsNoTracking()
            .AnyAsync(
                user =>
                    user.Id != userId
                    && user.IsActive
                    && user.Roles.Any(role => role.Role == RoleName.OrganizationAdministrator),
                cancellationToken
            );

    private static bool IsActiveOrganizationAdministrator(User user) =>
        user.IsActive && user.Roles.Any(role => role.Role == RoleName.OrganizationAdministrator);

    private static UserResponse ToResponse(User user) =>
        new(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Username,
            user.Email,
            user.IsActive,
            user.CreatedAt,
            user.UpdatedAt,
            user.Roles.Select(userRole => RoleMapping.ToResponse(userRole.Role))
                .OrderBy(role => role.Code, StringComparer.Ordinal)
                .ToArray()
        );
}
