// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Security.Claims;
using System.Text.Json;
using KKApp.Identity.Abstractions;
using KKApp.Identity.Domain;
using KKApp.Identity.Server.Helpers;
using KKApp.Identity.Server.Services;
using KKApp.Identity.Server.ViewModels;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

// ============================================================================

namespace KKApp.Identity.Server.Controllers;

/// <summary>
/// The OpenID Connect endpoints (authorize, token, logout). Follows the Dantooine sample of
/// openiddict-samples, with these differences:
/// <list type="bullet">
/// <item>
/// First-party clients (implicit consent) get an <b>ad hoc</b> authorization per login instead of a shared
/// permanent one. Every sign-in is therefore its own session that the backend can list and revoke.
/// Third-party clients (explicit consent) get a <b>permanent</b> authorization: that is the remembered consent.
/// </item>
/// <item>
/// Tokens carry <c>permission</c> claims, computed by <see cref="TokenIdentityFactory"/> (what the user owns, limited
/// to what was granted), and the <c>aud</c> is always <see cref="IdentityDefaults.Audience"/>.
/// </item>
/// </list>
/// </summary>
public class AuthorizationController(
    IOpenIddictApplicationManager applicationManager,
    IOpenIddictAuthorizationManager authorizationManager,
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
    TokenIdentityFactory identityFactory,
    TimeProvider time
) : Controller
{
    [HttpGet("~/connect/authorize"), HttpPost("~/connect/authorize"), IgnoreAntiforgeryToken]
    public async Task<IActionResult> Authorize()
    {
        var request = HttpContext.GetOpenIddictServerRequest() ??
            throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

        // Redirect to the login page when there is no session, or when the client asked for a fresh one
        // (prompt=login, max_age=0, or a session older than max_age).
        var result = await HttpContext.AuthenticateAsync();
        if (result is not { Succeeded: true } ||
            ((request.HasPromptValue(PromptValues.Login) || request.MaxAge is 0 ||
             (request.MaxAge is not null && result.Properties?.IssuedUtc is not null &&
              time.GetUtcNow() - result.Properties.IssuedUtc > TimeSpan.FromSeconds(request.MaxAge.Value))) &&
            TempData["IgnoreAuthenticationChallenge"] is null or false))
        {
            if (request.HasPromptValue(PromptValues.None))
            {
                return Reject(Errors.LoginRequired, "The user is not logged in.");
            }

            // Avoids an endless login -> authorize -> login loop when prompt=login is used.
            TempData["IgnoreAuthenticationChallenge"] = true;

            return Challenge(new AuthenticationProperties
            {
                RedirectUri = Request.PathBase + Request.Path + QueryString.Create(
                    Request.HasFormContentType ? Request.Form : Request.Query)
            });
        }

        var user = await userManager.GetUserAsync(result.Principal) ??
            throw new InvalidOperationException("The user details cannot be retrieved.");

        var application = await applicationManager.FindByClientIdAsync(request.ClientId!) ??
            throw new InvalidOperationException("Details concerning the calling client application cannot be found.");

        // Permanent authorizations are the remembered consent of third-party apps.
        var authorizations = await authorizationManager.FindAsync(
            subject: await userManager.GetUserIdAsync(user),
            client: await applicationManager.GetIdAsync(application),
            status: Statuses.Valid,
            type: AuthorizationTypes.Permanent,
            scopes: request.GetScopes()).ToListAsync();

        switch (await applicationManager.GetConsentTypeAsync(application))
        {
            // Consent is granted out of band (e.g. by a sysadmin): nothing found means no access.
            case ConsentTypes.External when authorizations.Count is 0:
                return Reject(Errors.ConsentRequired, "The logged in user is not allowed to access this client application.");

            // First-party (implicit), already consented, or consent granted out of band: no consent screen.
            case ConsentTypes.Implicit:
            case ConsentTypes.External when authorizations.Count is not 0:
            case ConsentTypes.Explicit when authorizations.Count is not 0 && !request.HasPromptValue(PromptValues.Consent):
                return await IssueAsync(user, application, request, authorizations.LastOrDefault());

            // Consent is needed but the client doesn't want any interaction.
            case ConsentTypes.Explicit when request.HasPromptValue(PromptValues.None):
            case ConsentTypes.Systematic when request.HasPromptValue(PromptValues.None):
                return Reject(Errors.ConsentRequired, "Interactive user consent is required.");

            // Everything else: show the consent screen.
            default:
                return View(new AuthorizeViewModel(
                    ApplicationName: await applicationManager.GetLocalizedDisplayNameAsync(application) ?? request.ClientId!,
                    UserName: await userManager.GetUserNameAsync(user) ?? string.Empty,
                    Scopes: [.. request.GetScopes().Select(scope => new ScopeInfo(scope, scope))]));
        }
    }

    /// <summary>
    /// The user pressed "Allow" on the consent screen.
    /// </summary>
    [Authorize, FormValueRequired("submit.Accept")]
    [HttpPost("~/connect/authorize"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept()
    {
        var request = HttpContext.GetOpenIddictServerRequest() ??
            throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

        var user = await userManager.GetUserAsync(User) ??
            throw new InvalidOperationException("The user details cannot be retrieved.");

        var application = await applicationManager.FindByClientIdAsync(request.ClientId!) ??
            throw new InvalidOperationException("Details concerning the calling client application cannot be found.");

        var authorizations = await authorizationManager.FindAsync(
            subject: await userManager.GetUserIdAsync(user),
            client: await applicationManager.GetIdAsync(application),
            status: Statuses.Valid,
            type: AuthorizationTypes.Permanent,
            scopes: request.GetScopes()).ToListAsync();

        // Same check as above: this POST-only endpoint must not be abusable to skip an external authorization.
        if (authorizations.Count is 0 && await applicationManager.HasConsentTypeAsync(application, ConsentTypes.External))
        {
            return Reject(Errors.ConsentRequired, "The logged in user is not allowed to access this client application.");
        }

        return await IssueAsync(user, application, request, authorizations.LastOrDefault());
    }

    /// <summary>
    /// The user pressed "Deny": tells OpenIddict to redirect back to the client with access_denied.
    /// </summary>
    [Authorize, FormValueRequired("submit.Deny")]
    [HttpPost("~/connect/authorize"), ValidateAntiForgeryToken]
    public IActionResult Deny() => Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

    [HttpGet("~/connect/logout")]
    public IActionResult Logout() => View();

    [ActionName(nameof(Logout)), HttpPost("~/connect/logout"), ValidateAntiForgeryToken]
    public async Task<IActionResult> LogoutPost()
    {
        // Ends the SSO session. Authorizations and refresh tokens are left alone on purpose: signing out of
        // the IdP is not the same as revoking an app. Revoking is done through the backend's sessions API.
        await signInManager.SignOutAsync();

        return SignOut(
            authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
            properties: new AuthenticationProperties { RedirectUri = "/" });
    }

    [HttpPost("~/connect/token"), IgnoreAntiforgeryToken, Produces("application/json")]
    public async Task<IActionResult> Exchange()
    {
        var request = HttpContext.GetOpenIddictServerRequest() ??
            throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

        if (!request.IsAuthorizationCodeGrantType() && !request.IsRefreshTokenGrantType())
            throw new InvalidOperationException("The specified grant type is not supported.");

        // The principal stored in the authorization code / refresh token.
        var result = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

        var user = await userManager.FindByIdAsync(result.Principal!.GetClaim(Claims.Subject)!);
        if (user is null)
            return Reject(Errors.InvalidGrant, "The token is no longer valid.");

        // Accounts can be locked, disabled or lose their confirmed email after the token was issued.
        if (!await signInManager.CanSignInAsync(user) || await userManager.IsLockedOutAsync(user))
            return Reject(Errors.InvalidGrant, "The user is no longer allowed to sign in.");

        var application = await applicationManager.FindByClientIdAsync(request.ClientId!) ??
            throw new InvalidOperationException("Details concerning the calling client application cannot be found.");

        var identity = new ClaimsIdentity(result.Principal.Claims,
            authenticationType: TokenValidationParameters.DefaultAuthenticationType,
            nameType: Claims.Name,
            roleType: Claims.Role);

        // Re-evaluate everything that can change over time (name, email, roles, permissions) so
        // a refresh token never hands out more than the user is allowed today.
        await identityFactory.PopulateAsync(identity, user, await IsFirstPartyAsync(application));
        identity.SetDestinations(TokenIdentityFactory.GetDestinations);

        return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    // ------------------------------------------------------------------------

    /// <summary>
    /// Builds the identity for the user and returns the sign-in result that makes OpenIddict issue the code / tokens.
    /// </summary>
    private async Task<IActionResult> IssueAsync(
        ApplicationUser user,
        object application,
        OpenIddictRequest request,
        object? permanent
    )
    {
        var firstParty = await IsFirstPartyAsync(application);

        var identity = new ClaimsIdentity(
            authenticationType: TokenValidationParameters.DefaultAuthenticationType,
            nameType: Claims.Name,
            roleType: Claims.Role);

        // The granted scopes match the requested ones. To let users untick scopes, restrict this list.
        identity.SetScopes(request.GetScopes());
        identity.SetResources(IdentityDefaults.Audience);
        await identityFactory.PopulateAsync(identity, user, firstParty);

        var authorization = permanent ?? await CreateAuthorizationAsync(user, application, identity, firstParty);

        identity.SetAuthorizationId(await authorizationManager.GetIdAsync(authorization));
        identity.SetDestinations(TokenIdentityFactory.GetDestinations);

        return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    private async Task<object> CreateAuthorizationAsync(
        ApplicationUser user,
        object application,
        ClaimsIdentity identity,
        bool firstParty
    )
    {
        var descriptor = new OpenIddictAuthorizationDescriptor
        {
            ApplicationId = await applicationManager.GetIdAsync(application),
            CreationDate = time.GetUtcNow(),
            Principal = new ClaimsPrincipal(identity),
            Status = Statuses.Valid,
            Subject = await userManager.GetUserIdAsync(user),
            // Ad hoc: one per sign-in, so every browser/device is a revocable session.
            // Permanent: the remembered consent of a third-party app.
            Type = firstParty ? AuthorizationTypes.AdHoc : AuthorizationTypes.Permanent
        };

        descriptor.Scopes.UnionWith(identity.GetScopes());

        // What the backend shows in the user's session list.
        if (HttpContext.Connection.RemoteIpAddress is { } ip)
            descriptor.Properties["ip_address"] = JsonSerializer.SerializeToElement(ip.ToString());

        var agent = Request.Headers.UserAgent.ToString();
        if (agent.Length > 0)
            descriptor.Properties["user_agent"] = JsonSerializer.SerializeToElement(agent.Length > 256 ? agent[..256] : agent);

        return await authorizationManager.CreateAsync(descriptor);
    }

    /// <summary>
    /// First-party clients are registered with implicit consent, see <see cref="Clients.Create"/>.
    /// </summary>
    private async Task<bool> IsFirstPartyAsync(object application)
        => await applicationManager.HasConsentTypeAsync(application, ConsentTypes.Implicit);

    /// <summary>
    /// Makes OpenIddict answer with an OAuth error (redirected back to the client when possible).
    /// </summary>
    private ForbidResult Reject(string error, string description) => Forbid(
        authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
        properties: new AuthenticationProperties(new Dictionary<string, string?>
        {
            [OpenIddictServerAspNetCoreConstants.Properties.Error] = error,
            [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = description
        }));
}
