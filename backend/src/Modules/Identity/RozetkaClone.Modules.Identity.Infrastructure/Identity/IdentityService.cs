using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using RozetkaClone.Modules.Identity.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Identity.Domain.Enums;
using RozetkaClone.Modules.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http.Timeouts;

namespace RozetkaClone.Modules.Identity.Infrastructure.Identity;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IUserRepository userRepository,
    IdentityDbContext dbContext) : IIdentityService
{
    public async Task<(bool Succeeded, Guid UserId, IEnumerable<string> Errors)> CreateUserAsync(
        string email,
        string password,
        string role,
        CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return (false, Guid.Empty, createResult.Errors.Select(e => e.Description));
        }

        if(!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }   

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            return (false, Guid.Empty, roleResult.Errors.Select(e => e.Description));
        }

        return (true, user.Id, []);
    }

    public async Task<(bool Succeeded, Guid UserId, string Email, IReadOnlyCollection<string> Roles)> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || !await userManager.CheckPasswordAsync(user, password))
        {
            return (false, Guid.Empty, string.Empty, []);
        }
        
        var roles = await userManager.GetRolesAsync(user);
        return (true, user.Id, user.Email ?? email, roles.ToArray());
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return null;
        }

        var profile = await userRepository.GetByIdentityUserIdAsync(user.Id, cancellationToken);
        if (profile is null)
        {
            return null;
        }

        var roles = await userManager.GetRolesAsync(user);

        return new UserDto(
            Id: profile.Id,
            Email: user.Email ?? string.Empty,
            FirstName: profile.FirstName,
            LastName: profile.LastName,
            MiddleName: profile.MiddleName,
            FullName: profile.FullName,
            PhoneNumber: profile.PhoneNumber,
            AvatarUrl: profile.AvatarUrl,
            IsStaff: profile.IsStaff,
            IsActive: profile.IsActive,
            Roles: [.. roles],
            CreatedAt: profile.CreatedAt);
    }

    public async Task<IReadOnlyCollection<string>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return [];
        }
        
        var roles = await userManager.GetRolesAsync(user);
        return [.. roles];
    }

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> AssignRoleAsync(
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return (false, ["User is not found."]);
        }

        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        if (await userManager.IsInRoleAsync(user, role))
        {
            return (true, []);
        }

        var result = await userManager.AddToRoleAsync(user, role);
        return result.Succeeded
            ? (true, [])
            : (false, result.Errors.Select(e => e.Description));
    }
    
    public async Task<(bool Succeeded, IEnumerable<string> Errors)> RemoveRoleAsync(
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return (false, ["User is not found."]);
        }

        var result = await userManager.RemoveFromRoleAsync(user, role);
        return result.Succeeded
            ? (true, [])
            : (false, result.Errors.Select(e => e.Description));
    }

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return (false, ["User is not found."]);
        }
        
        var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        return result.Succeeded
            ? (true, [])
            : (false, result.Errors.Select(e => e.Description));
    }

    public async Task<PagedUsersDto> GetUsersAsync(
        bool? isStaff,
        string? searchTerm,
        string? role,
        bool? isActive,
        string? sortBy,
        bool sortDescending,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var query = from profile in dbContext.UserProfiles.AsNoTracking()
                    join user in dbContext.Users.AsNoTracking()
                        on profile.IdentityUserId equals user.Id
                    select new { Profile = profile, User = user };

        if (isStaff.HasValue)
        {
            query = query.Where(x => x.Profile.IsStaff == isStaff.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.Profile.IsActive == isActive.Value);
        }

        if (!string.IsNullOrEmpty(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(x =>
                x.Profile.FirstName.ToLower().Contains(term) ||
                x.Profile.LastName.ToLower().Contains(term) ||
                (x.Profile.MiddleName != null && x.Profile.MiddleName.ToLower().Contains(term)) ||
                (x.User.Email != null && x.User.Email.ToLower().Contains(term)) ||
                (x.Profile.PhoneNumber != null && x.Profile.PhoneNumber.Contains(term)));
        }

        if (!string.IsNullOrEmpty(role))
        {
            var roleId = await dbContext.Roles
                .Where(r => r.Name == role)
                .Select(r => (Guid?)r.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (roleId is null)
            {
                return new PagedUsersDto([], 0, page, pageSize);
            }
            query = query.Where(x => dbContext.UserRoles
                .Any(ur => ur.UserId == x.User.Id && ur.RoleId == roleId.Value));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = sortBy?.ToLower() switch
        {
            "lastname" => sortDescending
                ? query.OrderByDescending(x => x.Profile.LastName)
                : query.OrderBy(x => x.Profile.LastName),
            "email" => sortDescending
                ? query.OrderByDescending(x => x.User.Email)
                : query.OrderBy(x => x.User.Email),
            "status" => sortDescending
                ? query.OrderByDescending(x => x.Profile.IsActive)
                : query.OrderBy(x => x.Profile.IsActive),
            _ => sortDescending
                ? query.OrderByDescending(x => x.Profile.CreatedAt)
                : query.OrderBy(x => x.Profile.CreatedAt)
        };
        
        var pagedData = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var identityUserIds = pagedData.Select(x => x.User.Id).ToList();

        var userRolesMap = await (from ur in dbContext.UserRoles.AsNoTracking()
                                  join r in dbContext.Roles.AsNoTracking() on ur.RoleId equals r.Id
                                  where identityUserIds.Contains(ur.UserId)
                                  select new { ur.UserId, RoleName = r.Name! })
            .GroupBy(x => x.UserId)
            .ToDictionaryAsync(
                g => g.Key,
                g => (IReadOnlyCollection<string>)[.. g.Select(x => x.RoleName)],
                cancellationToken);

        var items = pagedData.Select(x =>
        {
            userRolesMap.TryGetValue(x.User.Id, out var roles);
            return new UserDto(
                Id: x.Profile.Id,
                Email: x.User.Email ?? string.Empty,
                FirstName: x.Profile.FirstName,
                LastName: x.Profile.LastName,
                MiddleName: x.Profile.MiddleName,
                FullName: x.Profile.FullName,
                PhoneNumber: x.Profile.PhoneNumber,
                AvatarUrl: x.Profile.AvatarUrl,
                IsStaff: x.Profile.IsStaff,
                IsActive: x.Profile.IsActive,
                Roles: roles ?? [],
                CreatedAt: x.Profile.CreatedAt);
        }).ToList();

        return new PagedUsersDto(items, totalCount, page, pageSize);
    }

    public async Task<(bool Succeeded, Guid UserId, string Email, string FirstName, string LastName, IReadOnlyCollection<string> Roles, IEnumerable<string> Errors)> FindOrCreateExternalUserAsync(
        string provider,
        string providerKey,
        string email,
        string firstName,
        string lastName,
        string? avatarUrl,
        CancellationToken cancellationToken = default)
    {
        var loginInfo = new UserLoginInfo(provider, providerKey, provider);
        var user = await userManager.FindByLoginAsync(provider, providerKey);

        if (user is null)
        {
            user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    return (false, Guid.Empty, string.Empty, string.Empty, string.Empty, [], createResult.Errors.Select(e => e.Description));
                }

                await userManager.AddToRoleAsync(user, nameof(UserRole.Customer));
            }
            
            var addLoginResult = await userManager.AddLoginAsync(user, loginInfo);
            if (!addLoginResult.Succeeded)
            {
                return (false, Guid.Empty, string.Empty, string.Empty, string.Empty, [], addLoginResult.Errors.Select(e => e.Description));
            }
        }

        var profile = await userRepository.GetByIdentityUserIdAsync(user.Id, cancellationToken);
        if (profile is null)
        {
            profile = new Domain.Entities.UserProfile
            {
                Id = Guid.NewGuid(),
                IdentityUserId = user.Id,
                FirstName = string.IsNullOrWhiteSpace(firstName) ? email.Split('@')[0] : firstName,
                LastName = lastName ?? string.Empty,
                AvatarUrl = avatarUrl,
                IsStaff = false,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await userRepository.AddAsync(profile, cancellationToken);
            await userRepository.SaveChangesAsync(cancellationToken);
        }
        else if (!profile.IsActive)
        {
            return (false, Guid.Empty, string.Empty, string.Empty, string.Empty, [], ["User account is deactivated."]);
        }

        var roles = (await userManager.GetRolesAsync(user)).ToList();
        return (true, user.Id, user.Email!, profile.FirstName, profile.LastName, roles, []);
    }
}
