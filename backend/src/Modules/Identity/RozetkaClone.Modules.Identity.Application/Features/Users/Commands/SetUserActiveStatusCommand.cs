using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Users.Commands;

public sealed record SetUserActiveStatusCommand(Guid ProfileId, bool IsActive) : IRequest;

public sealed class SetUserActiveStatusCommandHandler(
    IUserRepository userRepository) : IRequestHandler<SetUserActiveStatusCommand>
{
    public async Task Handle(SetUserActiveStatusCommand request, CancellationToken cancellationToken)
    {
        var profile = await userRepository.GetByIdAsync(request.ProfileId, cancellationToken)
            ?? throw new KeyNotFoundException("User profile is not found.");
        
        profile.IsActive = request.IsActive;
        profile.UpdatedAt = DateTime.UtcNow;

        userRepository.Update(profile);
        await userRepository.SaveChangesAsync(cancellationToken);
    }
}
