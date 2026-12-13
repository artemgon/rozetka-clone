using System;
using System.Collections.Generic;
using System.Text;
using RozetkaClone.Modules.Identity.Application.DTOs;

namespace RozetkaClone.Modules.Identity.Application.Interfaces;

public interface ITokenService
{
    Task<TokenDto> GenerateTokensAsync(
        Guid userId,
        string email,
        IReadOnlyCollection<string> roles,
        bool isStaff,
        CancellationToken cancellationToken = default);
    
    Task<TokenDto?> RefreshTokensAsync(
        string accessToken,
        string refreshToken,
        CancellationToken cancellationToken = default);

    Task RevokeRefreshTokensAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);
}


