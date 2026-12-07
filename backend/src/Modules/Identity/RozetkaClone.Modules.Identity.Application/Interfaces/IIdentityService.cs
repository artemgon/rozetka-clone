using System;
using System.Collections.Generic;
using System.Text;
using RozetkaClone.Modules.Identity.Application.DTOs;

namespace RozetkaClone.Modules.Identity.Application.Interfaces;

public interface IIdentityService
{
    Task<(bool Succeeded, Guid UserId, IEnumerable<string> Errors)> CreateUserAsync(
        string email,
        string password,
        string role,
        CancellationToken cancellationToken = default
        );
    
    Task<(bool Succeeded, Guid UserId, string Email, IReadOnlyCollection<string> Roles)> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default
        );

    Task<PagedUsersDto> GetUsersAsync(
        bool? isStaff,
        string? searchTerm,
        string? role,
        bool? isActive,
        string? sortBy,
        bool sortDescending,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(bool Succeeded, Guid UserId, string Email, string FirstName, string LastName, IReadOnlyCollection<string> Roles, IEnumerable<string> Errors)> FindOrCreateExternalUserAsync(
        string provider,
        string providerKey,
        string email,
        string firstName,
        string lastName,
        string? avatarUrl,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<string>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, IEnumerable<string> Errors)> AssignRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, IEnumerable<string> Errors)> RemoveRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);
    Task<(bool Succeeded, IEnumerable<string> Errors)> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
}
