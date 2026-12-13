using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using RozetkaClone.Modules.Identity.Application.DTOs;

namespace RozetkaClone.Modules.Identity.Application.Features.Users.Queries;

public sealed record GetUserByIdQuery(Guid UserId) : IRequest<UserDto?>;

public sealed class GetUserByIdQueryHandler(
    IIdentityService identityService) : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        return await identityService.GetUserByIdAsync(request.UserId, cancellationToken);
    }
}
