using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using RozetkaClone.Modules.Identity.Domain.Entities;
using RozetkaClone.Modules.Identity.Domain.Enums;


namespace RozetkaClone.Modules.Identity.Application.Features.Authentication.Commands;

public sealed record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? MiddleName = null,
    string? PhoneNumber = null) : IRequest<AuthResponseDto>;

public sealed class RegisterCommandHandler(
    IIdentityService identityService,
    IUserRepository userRepository,
    ITokenService tokenService) : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var defaultRole = nameof(UserRole.Customer);

        var (succeeded, userId, errors) = await identityService.CreateUserAsync(
            request.Email,
            request.Password,
            defaultRole,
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
            IsStaff = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await userRepository.AddAsync(profile, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        var roles = new[] { defaultRole };
        var tokens = await tokenService.GenerateTokensAsync(
            userId,
            request.Email,
            roles,
            isStaff: false,
            cancellationToken);

        var userDto = new UserDto (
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
            Roles: roles,
            CreatedAt: profile.CreatedAt);

        return new AuthResponseDto(userDto, tokens);
    }
}
