using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Authentication.Commands;

public sealed record LoginCommand(
    string Email,
    string Password) : IRequest<AuthResponseDto>;

public sealed class LoginCommandHandler(
    IIdentityService identityService,
    IUserRepository userRepository,
    ITokenService tokenService) : IRequestHandler<LoginCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var (succeeded, userId, email, roles) = await identityService.ValidateCredentialsAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (!succeeded)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var profile = await userRepository.GetByIdentityUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("User profile is not found.");

        if (!profile.IsActive)
        {
            throw new UnauthorizedAccessException("User account is deactivated.");
        }

        var tokens = await tokenService.GenerateTokensAsync(
            userId,
            email,
            roles,
            profile.IsStaff,
            cancellationToken); 

        var userDto = new UserDto(
            Id: profile.Id,
            Email: email,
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
