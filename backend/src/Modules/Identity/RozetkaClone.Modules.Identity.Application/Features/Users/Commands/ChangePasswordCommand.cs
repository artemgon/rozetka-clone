using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Users.Commands;

public sealed record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword) : IRequest;

public sealed class ChangePasswordCommandHandler(
    ICurrentUserService currentUserService,
    IIdentityService identityService) : IRequestHandler<ChangePasswordCommand>
{
    public async Task Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId
            ?? throw new UnauthorizedAccessException("User is not authenticated.");

        var (succeeded, errors) = await identityService.ChangePasswordAsync(
            userId,
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);

        if (!succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", errors));
        }
    }
}
