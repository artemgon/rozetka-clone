using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Authentication.Queries;

public sealed record GetCurrentUserQuery : IRequest<UserProfileDto>;

public sealed class GetCurrentUserQueryHandler(
    ICurrentUserService currentUserService,
    IUserRepository userRepository) : IRequestHandler<GetCurrentUserQuery, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new UnauthorizedAccessException("User is not authenticated.");
        
        var profile = await userRepository.GetByIdentityUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("User profile not found.");

        return new UserProfileDto(
            Id: profile.Id,
            IdentityUserId: profile.IdentityUserId,
            Email: currentUserService.Email ?? string.Empty,
            FirstName: profile.FirstName,
            LastName: profile.LastName,
            MiddleName: profile.MiddleName,
            PhoneNumber: profile.PhoneNumber,
            AvatarUrl: profile.AvatarUrl,
            DateOfBirth: profile.DateOfBirth,
            IsStaff: profile.IsStaff,
            IsActive: profile.IsActive,
            Roles: currentUserService.Roles);
    }
}
