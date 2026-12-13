using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Application.Features.Authentication.Commands;

public sealed record RefreshTokenCommand(
    string AccessToken,
    string RefreshToken) : IRequest<TokenDto>;

public sealed class RefreshTokenCommandHandler(ITokenService tokenService)
    : IRequestHandler<RefreshTokenCommand, TokenDto>
{
    public async Task<TokenDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokens = await tokenService.RefreshTokensAsync(
            request.AccessToken,
            request.RefreshToken,
            cancellationToken);
        
        return tokens ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");
    }
}
