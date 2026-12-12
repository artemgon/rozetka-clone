using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Users.Commands;

public sealed record UpdateAvatarCommand(string? AvatarUrl) : IRequest;

public sealed class UpdateAvatarCommandHandler(
    ICurrentUserService currentUserService,
    IUserRepository userRepository) : IRequestHandler<UpdateAvatarCommand>
{
    public async Task Handle(UpdateAvatarCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new UnauthorizedAccessException("User is not authenticated.");
        
        var profile = await userRepository.GetByIdentityUserIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException("User profile was not found.");
        
        profile.AvatarUrl = string.IsNullOrWhiteSpace(request.AvatarUrl)
            ? null
            : request.AvatarUrl.Trim();
        profile.UpdatedAt = DateTime.UtcNow;

        userRepository.Update(profile);
        await userRepository.SaveChangesAsync(cancellationToken);
    }
}
