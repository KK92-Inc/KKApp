// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using OpenIddict.EntityFrameworkCore.Models;
using static OpenIddict.Abstractions.OpenIddictConstants;

using KKApp.Backend.Models.Response.Sessions;
using KKApp.Identity.Abstractions;
using KKApp.Identity.Abstractions.Extensions;
using KKApp.Identity.Database;

// ============================================================================

namespace KKApp.Backend.API.Controllers;

/// <summary>
/// The signed in user's own sessions and connected apps. Reads straight from the identity database,
/// revokes through the OpenIddict managers so the IdP refuses the matching refresh tokens right away.
/// <para>
/// Access tokens are self-contained JWTs: a revoked session stops working when its current access
/// token expires (10 minutes), not instantly.
/// </para>
/// </summary>
[Route("sessions")]
[Authorize, ApiController]
public class SessionController(
    IdentityDatabaseContext identity,
    IOpenIddictAuthorizationManager authorizations,
    IOpenIddictTokenManager tokens
) : Controller
{
    /// <summary>
    /// Id of the authorization the current access token was issued under (private OpenIddict claim).
    /// </summary>
    private string? CurrentAuthorizationId => User.FindFirst(Claims.Private.AuthorizationId)?.Value;

    [EndpointSummary("List sessions")]
    [EndpointDescription("Lists the user's active sessions and the third-party apps they granted access to.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesErrorResponseType(typeof(ProblemDetails))]
    [Authorize(Policy = ApplicationPermissions.SessionsRead)]
    [HttpGet, Produces("application/json")]
    public async Task<ActionResult<IEnumerable<SessionDTO>>> GetAll(CancellationToken token)
    {
        var subject = User.GetUserId().ToString();
        var current = CurrentAuthorizationId;

        var rows = await identity.Set<OpenIddictEntityFrameworkCoreAuthorization>()
            .AsNoTracking()
            .Where(a => a.Subject == subject && a.Status == Statuses.Valid)
            .OrderByDescending(a => a.CreationDate)
            .Select(a => new
            {
                a.Id,
                a.Scopes,
                a.Properties,
                a.CreationDate,
                ClientId = a.Application!.ClientId,
                ClientName = a.Application.DisplayName,
                ConsentType = a.Application.ConsentType,
                LastActive = a.Tokens.Max(t => t.CreationDate)
            })
            .ToListAsync(token);

        return Ok(rows.Select(r =>
        {
            var properties = Parse<Dictionary<string, string?>>(r.Properties);

            return new SessionDTO
            {
                Id = r.Id!,
                ClientId = r.ClientId ?? string.Empty,
                ClientName = r.ClientName ?? r.ClientId ?? string.Empty,
                FirstParty = r.ConsentType == ConsentTypes.Implicit,
                Current = r.Id == current,
                Scopes = Parse<string[]>(r.Scopes) ?? [],
                CreatedAt = ToUtc(r.CreationDate) ?? default,
                LastActiveAt = ToUtc(r.LastActive),
                IpAddress = properties?.GetValueOrDefault("ip_address"),
                UserAgent = properties?.GetValueOrDefault("user_agent")
            };
        }));
    }

    [EndpointSummary("Revoke a session")]
    [EndpointDescription("Revokes one session or app grant. Its refresh tokens stop working immediately.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesErrorResponseType(typeof(ProblemDetails))]
    [Authorize(Policy = ApplicationPermissions.SessionsDelete)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Revoke(string id, CancellationToken token)
    {
        var authorization = await authorizations.FindByIdAsync(id, token);

        // Someone else's session looks exactly like one that doesn't exist.
        if (authorization is null || await authorizations.GetSubjectAsync(authorization, token) != User.GetUserId().ToString())
            return NotFound();

        await RevokeAsync(id, authorization, token);
        return NoContent();
    }

    [EndpointSummary("Revoke all other sessions")]
    [EndpointDescription("Revokes every session and app grant of the user except the one making this request, unless include_current is set.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesErrorResponseType(typeof(ProblemDetails))]
    [Authorize(Policy = ApplicationPermissions.SessionsDelete)]
    [HttpDelete]
    public async Task<IActionResult> RevokeAll([FromQuery(Name = "include_current")] bool includeCurrent, CancellationToken token)
    {
        var subject = User.GetUserId().ToString();
        var current = CurrentAuthorizationId;

        var ids = await identity.Set<OpenIddictEntityFrameworkCoreAuthorization>()
            .AsNoTracking()
            .Where(a => a.Subject == subject && a.Status == Statuses.Valid)
            .Select(a => a.Id!)
            .ToListAsync(token);

        foreach (var id in ids.Where(id => includeCurrent || id != current))
        {
            var authorization = await authorizations.FindByIdAsync(id, token);
            if (authorization is not null)
                await RevokeAsync(id, authorization, token);
        }

        return NoContent();
    }

    // ------------------------------------------------------------------------

    private async Task RevokeAsync(string id, object authorization, CancellationToken token)
    {
        await authorizations.TryRevokeAsync(authorization, token);
        await tokens.RevokeByAuthorizationIdAsync(id, token);
    }

    private static T? Parse<T>(string? json) where T : class
        => string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<T>(json);

    private static DateTimeOffset? ToUtc(DateTime? value)
        => value is { } date ? new DateTimeOffset(DateTime.SpecifyKind(date, DateTimeKind.Utc)) : null;
}
