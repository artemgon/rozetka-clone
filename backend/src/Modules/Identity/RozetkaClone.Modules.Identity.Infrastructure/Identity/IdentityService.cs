using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using RozetkaClone.Modules.Identity.Application.DTOs;

namespace RozetkaClone.Modules.Identity.Infrastructure.Identity;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IUserRepository userRepository) : IIdentityService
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
}
