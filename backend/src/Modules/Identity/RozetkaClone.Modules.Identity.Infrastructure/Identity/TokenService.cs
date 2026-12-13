using System;
using System.Collections.Generic;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RozetkaClone.Modules.Identity.Application.DTOs;
using RozetkaClone.Modules.Identity.Application.Interfaces;
using RozetkaClone.Modules.Identity.Domain.Entities;
using RozetkaClone.Modules.Identity.Infrastructure.Persistence;

namespace RozetkaClone.Modules.Identity.Infrastructure.Identity;

public sealed class TokenService(
    IOptions<JwtOptions> jwtOptions,
    IdentityDbContext dbContext) : ITokenService
{
    private readonly JwtOptions _options = jwtOptions.Value;

    public async Task<TokenDto> GenerateTokensAsync(
        Guid userId,
        string email,
        IReadOnlyCollection<string> roles,
        bool isStaff,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var accessTokenExpiresAt = now.AddMinutes(_options.AccessTokenExpirationMinutes);
        var refreshTokenExpiresAt = now.AddDays(_options.RefreshTokenExpirationDays);

        var accessToken = CreateJwtToken(userId, email, roles, isStaff, accessTokenExpiresAt);
        var refreshTokenValue = GenerateSecureToken();

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = refreshTokenValue,
            CreatedAt = now,
            ExpiresAt = refreshTokenExpiresAt
        };

        await dbContext.RefreshTokens.AddAsync(refreshTokenEntity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new TokenDto(
            AccessToken: accessToken,
            RefreshToken: refreshTokenValue,
            AccessTokenExpiresAt: accessTokenExpiresAt,
            RefreshTokenExpiresAt: refreshTokenExpiresAt
        );
    }

    public async Task<TokenDto?> RefreshTokensAsync(
        string accessToken, 
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var principal = GetPrincipalFromExpiredToken(accessToken);
        var userIdClaim = principal?.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal?.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return null;
        }

        var existingToken = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == refreshToken && x.UserId == userId, cancellationToken);
        
        if (existingToken is null || !existingToken.IsActive)
        {
            return null;
        }

        var email = principal?.FindFirstValue(ClaimTypes.Email)
            ?? principal?.FindFirstValue(JwtRegisteredClaimNames.Email)
            ?? string.Empty;

        var roles = principal?.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToArray() ?? [];
        
        var isStaff = bool.TryParse(principal?.FindFirstValue("is_staff"), out var staff) && staff;

        var now = DateTime.UtcNow;
        var accessTokenExpiresAt = now.AddMinutes(_options.AccessTokenExpirationMinutes);
        var refreshTokenExpiresAt = now.AddDays(_options.RefreshTokenExpirationDays);

        var newAccessToken = CreateJwtToken(userId, email, roles, isStaff, accessTokenExpiresAt);
        var newRefreshTokenValue = GenerateSecureToken();

        existingToken.RevokedAt = now;
        existingToken.ReplacedByToken = newRefreshTokenValue;

        var newRefreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = newRefreshTokenValue,
            CreatedAt = now,
            ExpiresAt = refreshTokenExpiresAt
        };

        await dbContext.RefreshTokens.AddAsync(newRefreshTokenEntity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new TokenDto(
            AccessToken: newAccessToken,
            RefreshToken: newRefreshTokenValue,
            AccessTokenExpiresAt: accessTokenExpiresAt,
            RefreshTokenExpiresAt: refreshTokenExpiresAt);
    }

    public async Task RevokeRefreshTokensAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var existingToken = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == refreshToken, cancellationToken);

        if (existingToken is not null && existingToken.IsActive)
        {
            existingToken.RevokedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private string CreateJwtToken(
        Guid userId,
        string email,
        IReadOnlyCollection<string> roles,
        bool isStaff,
        DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(ClaimTypes.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("is_staff", isStaff.ToString().ToLowerInvariant())
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = true,
            ValidAudience = _options.Audience,
            ValidateIssuer = true,
            ValidIssuer = _options.Issuer,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret)),
            ValidateLifetime = false
        };
        
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }

            return principal;
        }

        catch
        {
            return null;
        }
    }

    private static string GenerateSecureToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}

           