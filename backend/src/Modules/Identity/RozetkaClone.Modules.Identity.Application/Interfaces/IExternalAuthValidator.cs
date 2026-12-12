using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Identity.Application.Interfaces;

public sealed record ExternalUserInfo(
    string Provider,
    string ProviderKey,
    string Email,
    string FirstName,
    string LastName,
    string? AvatarUrl);

public interface IExternalAuthValidator
{
    Task<ExternalUserInfo?> ValidateAsync(string provider, string idOrAccessToken, CancellationToken cancellationToken = default);
}   
