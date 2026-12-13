using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Authentication.Commands;

public sealed record ExternalLoginCommand(
    string Provider,
    string Token) : IRequest<AuthResponseDto>;

public sealed class ExternalLoginCommandHandler(
    IExternalAuthValidator externalAuthValidator,
    IIdentityService identityService,
    ITokenService tokenService,
    IUserRepository userRepository) : IRequestHandler<ExternalLoginCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(ExternalLoginCommand request, CancellationToken cancellationToken)
    {
        var externalUser = await externalAuthValidator.ValidateAsync(
            request.Provider,
            request.Token,
            cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid external authentication token.");

        var (succeeded, userId, email, _, _, roles, errors) = await identityService.FindOrCreateExternalUserAsync(
            externalUser.Provider,
            externalUser.ProviderKey,
            externalUser.Email,
            externalUser.FirstName,
            externalUser.LastName,
            externalUser.AvatarUrl,
            cancellationToken);

        if (!succeeded) 
            throw new UnauthorizedAccessException(string.Join("; ", errors));

        var profile = await userRepository.GetByIdentityUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("User profile was not found.");
    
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
