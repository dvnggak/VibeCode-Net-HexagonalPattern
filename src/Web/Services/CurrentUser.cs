// -----------------------------------------------------------------------------------
// Filename: CurrentUser.cs
// Copyright (c) DAD RnD 2026. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

namespace NetCa.Web.Services;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public string? UserId => GetClaimValue(ClaimTypes.NameIdentifier) ?? GetClaimValue("sub");

    public string? UserName => GetClaimValue(ClaimTypes.Name) ?? GetClaimValue("preferred_username") ?? GetClaimValue("name") ?? GetClaimValue("username");

    public string? Email => GetClaimValue(ClaimTypes.Email) ?? GetClaimValue("email");

    public IReadOnlyCollection<string> Roles => GetClaims(ClaimTypes.Role);

    public IReadOnlyDictionary<string, string> Claims => GetAllClaims();

    public bool HasClaim(string type, string value)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        return principal?.HasClaim(type, value) ?? false;
    }

    private string? GetClaimValue(string claimType)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        return principal?.FindFirstValue(claimType);
    }

    private IReadOnlyCollection<string> GetClaims(string claimType)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal is null)
        {
            return Array.Empty<string>();
        }

        return principal.FindAll(claimType)
            .Select(c => c.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    private IReadOnlyDictionary<string, string> GetAllClaims()
    {
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Claims is null)
        {
            return new Dictionary<string, string>();
        }

        var dict = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var claim in principal.Claims)
        {
            if (string.IsNullOrWhiteSpace(claim.Type) || string.IsNullOrWhiteSpace(claim.Value))
            {
                continue;
            }

            dict[claim.Type] = claim.Value;
        }

        return dict;
    }
}
