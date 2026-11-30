using EyeCamp.Application.Common.Models;
using EyeCamp.Application.Exceptions;
using EyeCamp.Application.Modules.Users.DTOs;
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
            throw UsernameConflict();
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
            DateTime.UtcNow
        );

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(user);
    }

    public async Task<PagedResult<UserResponse>> GetPageAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        var users = dbContext.Users.AsNoTracking();
        var totalCount = await users.CountAsync(cancellationToken);
        var items = await users
            .OrderBy(user => user.Username)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(user => new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Username,
                user.Email,
                user.IsActive,
                user.CreatedAt,
                user.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserResponse>(items, page, pageSize, totalCount);
    }

    public async Task<UserResponse> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await dbContext
            .Users.AsNoTracking()
            .Where(user => user.Id == id)
            .Select(user => new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Username,
                user.Email,
                user.IsActive,
                user.CreatedAt,
                user.UpdatedAt
            ))
            .FirstOrDefaultAsync(cancellationToken);

        return user ?? throw UserNotFound();
    }

    public async Task<UserResponse> UpdateAsync(
        Guid id,
        UpdateUserRequest request,
        CancellationToken cancellationToken
    )
    {
        var user = await dbContext.Users.FindAsync([id], cancellationToken);
        if (user is null)
        {
            throw UserNotFound();
        }

        var username = request.Username.Trim();
        if (
            await dbContext.Users.AnyAsync(
                existing => existing.Id != id && existing.Username == username,
                cancellationToken
            )
        )
        {
            throw UsernameConflict();
        }

        user.UpdateProfile(request.FirstName, request.LastName, username, request.Email);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(user);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.FindAsync([id], cancellationToken);
        if (user is null)
        {
            throw UserNotFound();
        }

        user.Deactivate();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static UserResponse ToResponse(User user) =>
        new(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Username,
            user.Email,
            user.IsActive,
            user.CreatedAt,
            user.UpdatedAt
        );

    private static BusinessConflictException UsernameConflict() =>
        new("user.username_conflict", "That username is already in use.");

    private static BusinessNotFoundException UserNotFound() =>
        new("user.not_found", "The user was not found.");
}
