using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using RozetkaClone.Modules.Identity.Application.DTOs;

namespace RozetkaClone.Modules.Identity.Application.Features.Users.Commands;

public sealed record UpdateProfileCommand(
    string FirstName,
    string LastName,
    string? MiddleName,
    string? PhoneNumber,
    string? AvatarUrl,
    DateTime? DateOfBirth) : IRequest<UserProfileDto>;

public sealed class UpdateProfileCommandHandler(
    ICurrentUserService currentUserService,
    IUserRepository userRepository) : IRequestHandler<UpdateProfileCommand, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new UnauthorizedAccessException("User is not authenticated.");

        var profile = await userRepository.GetByIdentityUserIdAsync(userId, cancellationToken)
            ?? throw new InvalidOperationException("User profile is not found.");
        
        profile.FirstName = request.FirstName;
        profile.LastName = request.LastName;
        profile.MiddleName = request.MiddleName;
        profile.PhoneNumber = request.PhoneNumber;
        profile.AvatarUrl = request.AvatarUrl;
        profile.DateOfBirth = request.DateOfBirth;
        profile.UpdatedAt = DateTime.UtcNow;

        userRepository.Update(profile);
        await userRepository.SaveChangesAsync(cancellationToken);
        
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