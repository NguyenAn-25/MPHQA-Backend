using DotNetSkeleton.Modules.AuthModule.DTOs.Requests;
using DotNetSkeleton.Modules.AuthModule.DTOs.Responses;
using DotNetSkeleton.Modules.AuthModule.Entities;
using DotNetSkeleton.Modules.AuthModule.Enums;
using DotNetSkeleton.Modules.AuthModule.Exceptions;
using DotNetSkeleton.Modules.AuthModule.Mappings;
using DotNetSkeleton.Modules.AuthModule.Services.Interfaces;
using DotNetSkeleton.Shared.Persistence;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DotNetSkeleton.Modules.AuthModule.Services;

public sealed class UserService(
    AppDbContext context,
    IPasswordHasher<UserEntity> passwordHasher) : IUsersService
{
    public async Task<PagedUsersResponseDto> ListAsync(
        ListUsersRequestDto request,
        CancellationToken cancellationToken)
    {
        var query = context.Users.AsNoTracking();
        var pagination = request.GetPaginationOptions();
        var search = request.Search?.Trim();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(user => user.Phone.Contains(search));
        if (request.Role is { } role)
            query = query.Where(user => user.Role == role);
        if (request.IsActive is { } isActive)
            query = query.Where(user => user.IsActive == isActive);
        if (request.IsVerified is { } isVerified)
            query = query.Where(user => user.IsVerified == isVerified);
        if (request.PermissionId is { } permissionId)
            query = query.Where(user => user.PermissionId == permissionId);
        if (request.CreatedFrom is { } createdFrom)
            query = query.Where(user => user.CreatedAt >= createdFrom);
        if (request.CreatedTo is { } createdTo)
            query = query.Where(user => user.CreatedAt <= createdTo);

        var totalCount = await query.CountAsync(cancellationToken);
        IQueryable<UserEntity> usersQuery = query
            .OrderBy(user => user.Id);
        if (pagination.IsEnabled)
        {
            var offset = ((long)pagination.Page - 1) * pagination.PageSize;
            if (offset > int.MaxValue)
                return new PagedUsersResponseDto([], pagination.Page, pagination.PageSize, totalCount);

            usersQuery = usersQuery.Skip((int)offset).Take(pagination.PageSize);
        }

        var users = await usersQuery
            .ProjectToType<UserSummaryResponseDto>(AuthMappingConfiguration.Config)
            .ToListAsync(cancellationToken);

        return new PagedUsersResponseDto(
            users,
            pagination.Page,
            pagination.IsEnabled ? pagination.PageSize : users.Count,
            totalCount);
    }

    public async Task<PagedAdminUsersResponseDto> ListAdminAsync(
        ListAdminUsersRequestDto request,
        CancellationToken cancellationToken)
    {
        var query = context.Users.AsNoTracking();
        var pagination = request.GetPaginationOptions();
        var search = request.Search?.Trim();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var hasPublicId = Guid.TryParse(search, out var publicId);
            query = query.Where(user =>
                user.Phone.Contains(search) ||
                context.Profiles.Any(profile =>
                    profile.UserId == user.Id && profile.Fullname.Contains(search)) ||
                (hasPublicId && user.PublicId == publicId));
        }

        if (request.Role is { } role)
            query = query.Where(user => user.Role == role);
        if (request.IsActive is { } isActive)
            query = query.Where(user => user.IsActive == isActive);
        if (request.IsVerified is { } isVerified)
            query = query.Where(user => user.IsVerified == isVerified);

        var totalCount = await query.CountAsync(cancellationToken);
        IQueryable<UserEntity> usersQuery = query.OrderBy(user => user.Id);
        if (pagination.IsEnabled)
        {
            var offset = ((long)pagination.Page - 1) * pagination.PageSize;
            if (offset > int.MaxValue)
                return new PagedAdminUsersResponseDto([], pagination.Page, pagination.PageSize, totalCount);

            usersQuery = usersQuery.Skip((int)offset).Take(pagination.PageSize);
        }

        var users = await usersQuery
            .Select(user => new AdminUserListItemResponseDto(
                user.Id,
                user.PublicId,
                user.Phone,
                user.Role,
                user.IsActive,
                user.IsVerified,
                user.VerifiedAt,
                user.CreatedAt,
                context.Profiles
                    .Where(profile => profile.UserId == user.Id)
                    .Select(profile => new AdminUserProfileResponseDto(
                        profile.Fullname,
                        profile.Avatar,
                        profile.Major,
                        profile.Gender,
                        profile.Birthdate,
                        profile.Address))
                    .SingleOrDefault()))
            .ToListAsync(cancellationToken);

        return new PagedAdminUsersResponseDto(
            users,
            pagination.Page,
            pagination.IsEnabled ? pagination.PageSize : users.Count,
            totalCount);
    }

    public async Task<UserDetailResponseDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .Where(user => user.Id == id)
            .ProjectToType<UserDetailResponseDto>(AuthMappingConfiguration.Config)
            .SingleOrDefaultAsync(cancellationToken);

        return user ?? throw new AuthUserNotFoundException();
    }

    public async Task<UserDetailResponseDto> CreateAsync(
        CreateUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var phone = request.Phone.Trim();
        if (await context.Users.AnyAsync(user => user.Phone == phone, cancellationToken))
            throw new AuthUserPhoneAlreadyInUseException();

        var permission = await ResolvePermissionAsync(request.PermissionId, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var user = new UserEntity
        {
            Phone = phone,
            IsActive = true,
            IsVerified = true,
            VerifiedAt = now,
            CreatedAt = now,
            Role = UserRole.Admin,
            PermissionId = permission.Id
        };
        user.Password = passwordHasher.HashPassword(user, request.Password);

        context.Users.Add(user);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsPhoneUniqueViolation(exception))
        {
            throw new AuthUserPhoneAlreadyInUseException();
        }

        return await GetByIdAsync(user.Id, cancellationToken);
    }

    public async Task<UserDetailResponseDto> UpdateAsync(
        int id,
        UpdateUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var user = await context.Users.SingleOrDefaultAsync(
            user => user.Id == id,
            cancellationToken);
        if (user is null)
            throw new AuthUserNotFoundException();
        if (user.Role != UserRole.Admin)
            throw new AuthUserRoleCannotHavePermissionException();

        var permission = await ResolvePermissionAsync(request.PermissionId, cancellationToken);
        if (user.PermissionId == permission.Id)
            return await GetByIdAsync(id, cancellationToken);

        await using (var transaction = await context.Database.BeginTransactionAsync(cancellationToken))
        {
            user.PermissionId = permission.Id;
            await RevokeActiveSessionsAsync(user.Id, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task UpdatePasswordAsync(
        int id,
        ChangeUserPasswordRequestDto request,
        CancellationToken cancellationToken)
    {
        var user = await context.Users.SingleOrDefaultAsync(
            user => user.Id == id,
            cancellationToken);
        if (user is null)
            throw new AuthUserNotFoundException();

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        user.Password = passwordHasher.HashPassword(user, request.NewPassword);
        await RevokeActiveSessionsAsync(user.Id, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<UserDetailResponseDto> UpdateStatusAsync(
        int id,
        UpdateUserStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        var user = await context.Users.SingleOrDefaultAsync(
            user => user.Id == id,
            cancellationToken);
        if (user is null)
            throw new AuthUserNotFoundException();

        var newStatus = request.IsActive!.Value;
        if (newStatus && !user.IsVerified)
            throw new AuthUserCannotBeActivatedBeforeVerificationException();
        if (user.IsActive == newStatus)
            return await GetByIdAsync(id, cancellationToken);

        await using (var transaction = await context.Database.BeginTransactionAsync(cancellationToken))
        {
            user.IsActive = newStatus;
            if (!newStatus)
                await RevokeActiveSessionsAsync(user.Id, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        return await GetByIdAsync(id, cancellationToken);
    }

    private async Task<PermissionEntity> ResolvePermissionAsync(
        int permissionId,
        CancellationToken cancellationToken)
    {
        var permission = await context.Permissions.SingleOrDefaultAsync(
            permission => permission.Id == permissionId && permission.IsActive,
            cancellationToken);

        return permission ?? throw new AuthUserPermissionUnavailableException();
    }

    private async Task RevokeActiveSessionsAsync(int userId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        await context.AuthSessions
            .Where(session => session.UserId == userId && session.RevokedAt == null)
            .ExecuteUpdateAsync(update => update.SetProperty(session => session.RevokedAt, now), cancellationToken);
    }

    private static bool IsPhoneUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: "IX_user_Phone"
        };
}
