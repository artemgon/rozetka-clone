using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Roles.Queries;

public sealed record GetUserRolesQuery(Guid UserId) : IRequest<IReadOnlyCollection<string>>;

public sealed class GetUserRolesQueryHandler(
    IIdentityService identityService) : IRequestHandler<GetUserRolesQuery, IReadOnlyCollection<string>>
{
    public async Task<IReadOnlyCollection<string>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
    {
        return await identityService.GetUserRolesAsync(request.UserId, cancellationToken);
    }
}
