using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Domain.Entities;
using RozetkaClone.Modules.Identity.Domain.Enums;

namespace RozetkaClone.Modules.Identity.Application.Features.Users.Commands;

public sealed record CreateStaffCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    UserRole Role,
    string? MiddleName = null,
    string? PhoneNumber = null) : IRequest<UserDto>;

public sealed class CreateStaffCommandHandler(
    IIdentityService identityService,
    IUserRepository userRepository) : IRequestHandler<CreateStaffCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {
        if (request.Role == UserRole.Customer)
        {
            throw new InvalidOperationException("Staff member cannot have the role of Customer.");
        }

        var roleName = request.Role.ToString();

        var (succeeded, userId, errors) = await identityService.CreateUserAsync(
            request.Email,
            request.Password,
            roleName,
            cancellationToken);

        if (!succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", errors));
        }

        var profile = new UserProfile
        {
            Id = Guid.NewGuid(),
            IdentityUserId = userId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            MiddleName = request.MiddleName,
            PhoneNumber = request.PhoneNumber,
            IsStaff = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

        await userRepository.AddAsync(profile, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        return new UserDto(
            Id: profile.Id,
            Email: request.Email,
            FirstName: profile.FirstName,
            LastName: profile.LastName,
            MiddleName: profile.MiddleName,
            FullName: profile.FullName,
            PhoneNumber: profile.PhoneNumber,
            AvatarUrl: profile.AvatarUrl,
            IsStaff: profile.IsStaff,
            IsActive: profile.IsActive,
            Roles: [roleName],
            CreatedAt: profile.CreatedAt);
    }
}
