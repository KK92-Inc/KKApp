// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Identity.Abstractions;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

// ============================================================================

namespace KKApp.Identity.Server;

/// <summary>
/// One place that decides what an OAuth client is allowed to do, used by both the IdP
/// (seeding the first-party frontend) and the backend (admin API creating third-party apps).
/// <list type="bullet">
/// <item><b>First party</b>: implicit consent, gets the user's full permission set via the <c>api</c> scope.</item>
/// <item><b>Third party</b>: explicit consent, and its tokens only carry the permissions the user granted as scopes.</item>
/// </list>
/// </summary>
public static class Clients
{
    /// <summary>
    /// Scopes that are not permissions (everything else must be an <see cref="AppPermissions"/> name).
    /// </summary>
    public static readonly string[] StandardScopes = [
        Scopes.OpenId,
        Scopes.Profile,
        Scopes.Email,
        Scopes.Roles,
        Scopes.OfflineAccess,
        IdentityDefaults.ApiScope
    ];

    /// <summary>
    /// Scopes a third party may ask for.
    /// </summary>
    public static readonly string[] ThirdPartyScopes = [
        Scopes.Profile,
        Scopes.Email,
        Scopes.OfflineAccess,
        // Fine grain permissions for scopes
        // Gives us exact details as to what an app can and can't do.
        // Session management stays first-party only: a third-party app must never be able
        // to list or sign out the user's other sessions.
        .. ApplicationPermissions.All.Where(p => !p.StartsWith("sessions:", StringComparison.Ordinal))
    ];

    public static OpenIddictApplicationDescriptor Create(
        string clientId,
        string displayName,
        bool firstParty,
        bool confidential,
        string? clientSecret,
        IEnumerable<Uri> redirectUris,
        IEnumerable<Uri> postLogoutRedirectUris,
        IEnumerable<string> scopes
    )
    {
        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = clientId,
            DisplayName = displayName,
            // Confidential clients (typically server-side apps) can protect a secret.
            // Browser and native apps cannot, so register them as public clients.
            ClientType = confidential ? ClientTypes.Confidential : ClientTypes.Public,
            ClientSecret = confidential ? clientSecret : null,
            // First-party clients skip the separate consent prompt. This is unrelated
            // to OAuth's Implicit Flow, which this server does not enable.
            ConsentType = firstParty ? ConsentTypes.Implicit : ConsentTypes.Explicit,
            // Allow authorization-code and refresh-token grants, but not other flows.
            Permissions =
            {
                Permissions.Endpoints.Authorization,
                Permissions.Endpoints.Token,
                Permissions.Endpoints.EndSession,
                Permissions.Endpoints.Revocation,
                Permissions.GrantTypes.AuthorizationCode,
                Permissions.GrantTypes.RefreshToken,
                Permissions.ResponseTypes.Code
            },
            // PKCE binds the authorization code to the client that started the flow.
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        };

        // Grant only the scopes registered for this client; "openid" is the OIDC protocol scope.
        foreach (var scope in scopes.Where(s => s is not Scopes.OpenId))
            descriptor.Permissions.Add(Permissions.Prefixes.Scope + scope);

        // Redirect only to pre-registered callback URLs after login or logout.
        foreach (var uri in redirectUris) descriptor.RedirectUris.Add(uri);
        foreach (var uri in postLogoutRedirectUris) descriptor.PostLogoutRedirectUris.Add(uri);
        return descriptor;
    }
}
