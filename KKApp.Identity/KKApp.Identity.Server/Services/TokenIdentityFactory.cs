// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Security.Claims;
using KKApp.Identity.Abstractions;
using KKApp.Identity.Domain;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

// ============================================================================

namespace KKApp.Identity.Server.Services;

/// <summary>
/// Single place that turns a user (and the scopes that were granted) into the claims that end
/// up in tokens. Used when issuing tokens at the authorization endpoint and again at the token
/// endpoint, so changes to a user's roles or permissions are picked up on the next refresh.
/// </summary>
public sealed class TokenIdentityFactory(
    UserManager<ApplicationUser> users,
    RoleManager<ApplicationRole> roles
)
{
    /// <summary>
    /// Writes the user's claims onto <paramref name="identity"/>. The identity must already carry
    /// its granted scopes (<c>SetScopes</c>), because the <c>permission</c> claims depend on them.
    /// </summary>
    /// <param name="firstParty">
    /// First-party clients that were granted the <c>api</c> scope receive the user's full permission set.
    /// Everyone else only receives permissions that are both owned by the user and granted as a scope.
    /// </param>
    public async Task PopulateAsync(ClaimsIdentity identity, ApplicationUser user, bool firstParty)
    {
        var userName = await users.GetUserNameAsync(user);

        identity.SetClaim(Claims.Subject, await users.GetUserIdAsync(user))
                .SetClaim(Claims.Email, await users.GetEmailAsync(user))
                .SetClaim(Claims.Name, user.DisplayName ?? userName)
                .SetClaim(Claims.PreferredUsername, userName)
                .SetClaims(Claims.Role, [.. await users.GetRolesAsync(user)]);

        var scopes = identity.GetScopes();
        var owned = await GetPermissionsAsync(user);

        IEnumerable<string> granted = firstParty && scopes.Contains(IdentityDefaults.ApiScope)
            ? owned
            : owned.Where(permission => scopes.Contains(permission));

        identity.SetClaims(IdentityDefaults.PermissionClaim, [.. granted.Order(StringComparer.Ordinal)]);
    }

    /// <summary>
    /// Permissions are <c>permission</c> claims on the user or on any of the user's roles.
    /// Values that are no longer in <see cref="ApplicationPermissions"/> are dropped.
    /// </summary>
    public async Task<HashSet<string>> GetPermissionsAsync(ApplicationUser user)
    {
        var found = new HashSet<string>(StringComparer.Ordinal);

        foreach (var claim in await users.GetClaimsAsync(user))
        {
            if (claim.Type == IdentityDefaults.PermissionClaim)
                found.Add(claim.Value);
        }

        foreach (var name in await users.GetRolesAsync(user))
        {
            var role = await roles.FindByNameAsync(name);
            if (role is null)
                continue;

            foreach (var claim in await roles.GetClaimsAsync(role))
            {
                if (claim.Type == IdentityDefaults.PermissionClaim)
                    found.Add(claim.Value);
            }
        }

        found.IntersectWith(ApplicationPermissions.All);
        return found;
    }

    /// <summary>
    /// By default claims are NOT included in tokens: each one needs a destination.
    /// </summary>
    public static IEnumerable<string> GetDestinations(Claim claim)
    {
        switch (claim.Type)
        {
            case Claims.Name or Claims.PreferredUsername:
                yield return Destinations.AccessToken;
                if (claim.Subject!.HasScope(Scopes.Profile))
                    yield return Destinations.IdentityToken;
                yield break;

            case Claims.Email:
                yield return Destinations.AccessToken;
                if (claim.Subject!.HasScope(Scopes.Email))
                    yield return Destinations.IdentityToken;
                yield break;

            case Claims.Role:
                yield return Destinations.AccessToken;
                if (claim.Subject!.HasScope(Scopes.Roles))
                    yield return Destinations.IdentityToken;
                yield break;

            // Permissions are for resource servers only, never for the client's identity token.
            case IdentityDefaults.PermissionClaim:
                yield return Destinations.AccessToken;
                yield break;

            // Never leak the security stamp, it's a secret.
            case "AspNet.Identity.SecurityStamp":
                yield break;

            default:
                yield return Destinations.AccessToken;
                yield break;
        }
    }
}
