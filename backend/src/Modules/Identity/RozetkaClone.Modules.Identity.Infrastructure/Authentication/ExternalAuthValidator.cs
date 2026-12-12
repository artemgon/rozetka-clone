using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using RozetkaClone.Modules.Identity.Application.Interfaces;

namespace RozetkaClone.Modules.Identity.Infrastructure.Authentication;

public sealed class ExternalAuthValidator(HttpClient httpClient) : IExternalAuthValidator
{
    public async Task<ExternalUserInfo?> ValidateAsync(
        string provider,
        string idOrAccessToken,
        CancellationToken cancellationToken = default)
    {
        return provider.Trim().ToLowerInvariant() switch
        {
            "google" => await ValidateGoogleAsync(idOrAccessToken, cancellationToken),
            "facebook" => await ValidateFacebookAsync(idOrAccessToken, cancellationToken),  
            _ => null
        };
    }

    private async Task<ExternalUserInfo?> ValidateGoogleAsync(string idToken, CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync(
            $"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(idToken)}",
            cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;

        var payload = await response.Content.ReadFromJsonAsync<GoogleTokenPayload>(cancellationToken);
        if (payload is null || string.IsNullOrWhiteSpace(payload.Email) || string.IsNullOrEmpty(payload.Sub))
            return null;

        return new ExternalUserInfo(
            Provider: "Google",
            ProviderKey: payload.Sub,
            Email: payload.Email,
            FirstName: payload.GivenName ?? payload.Name ?? payload.Email.Split('@')[0],
            LastName: payload.FamilyName ?? string.Empty,
            AvatarUrl: payload.Picture);
    }

    private async Task<ExternalUserInfo?> ValidateFacebookAsync(string accessToken, CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync(
            $"https://graph.facebook.com/me?fields=id,email,first_name,last_name,picture.type(large)&access_token={Uri.EscapeDataString(accessToken)}",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            return null;

        var payload = await response.Content.ReadFromJsonAsync<FacebookUserPayload>(cancellationToken);
        if (payload is null || string.IsNullOrWhiteSpace(payload.Id) || string.IsNullOrWhiteSpace(payload.Email))
            return null;

        return new ExternalUserInfo(
            Provider: "Facebook",
            ProviderKey: payload.Id,
            Email: payload.Email,
            FirstName: payload.FirstName ?? payload.Email.Split('@')[0],
            LastName: payload.LastName ?? string.Empty,
            AvatarUrl: payload.Picture?.Data?.Url);
    }

    private sealed record GoogleTokenPayload(
        [property: JsonPropertyName("sub")] string Sub,
        [property: JsonPropertyName("email")] string Email,
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("given_name")] string? GivenName,
        [property: JsonPropertyName("family_name")] string? FamilyName,
        [property: JsonPropertyName("picture")] string? Picture);

    private sealed record FacebookUserPayload(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("first_name")] string? FirstName,
        [property: JsonPropertyName("last_name")] string? LastName,
        [property: JsonPropertyName("picture")] FacebookPictureWrapper? Picture);

    private sealed record FacebookPictureWrapper(
        [property: JsonPropertyName("data")] FacebookPictureData? Data);

    private sealed record FacebookPictureData(
        [property: JsonPropertyName("url")] string? Url);
}
