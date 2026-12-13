using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Authentication.Commands;

public sealed record LogoutCommand(string RefreshToken) : IRequest;

public sealed class LogoutCommandHandler(ITokenService tokenService)
    : IRequestHandler<LogoutCommand>
{
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await tokenService.RevokeRefreshTokensAsync(request.RefreshToken, cancellationToken);
    }
}
