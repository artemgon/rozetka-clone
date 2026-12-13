using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Roles.Commands;

public sealed record AssignRoleCommand(Guid UserId, string Role) : IRequest;

public sealed class AssignRoleCommandHandler(
    IIdentityService identityService) : IRequestHandler<AssignRoleCommand>
{
    public async Task Handle(AssignRoleCommand request, CancellationToken cancellationToken)
    {
        var (succeeded, errors) = await identityService.AssignRoleAsync(
            request.UserId,
            request.Role,
            cancellationToken);

        if (!succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", errors));
        }
    }
}
