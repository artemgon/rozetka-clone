using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Roles.Commands;

public sealed record RemoveRoleCommand(Guid UserId, string Role) : IRequest;

public sealed class RemoveRoleCommandHandler(
    IIdentityService identityService) : IRequestHandler<RemoveRoleCommand>
{
    public async Task Handle(RemoveRoleCommand request, CancellationToken cancellationToken)
    {
        var (succeeded, errors) = await identityService.RemoveRoleAsync(
            request.UserId,
            request.Role,
            cancellationToken);

        if (!succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", errors));
        }
    }
}
