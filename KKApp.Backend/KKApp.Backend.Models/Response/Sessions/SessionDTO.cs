// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

// ============================================================================

namespace KKApp.Backend.Models.Response.Sessions;

/// <summary>
/// A sign-in of the user: either one of their own sessions (browser/device on a first-party client)
/// or an app they granted access to (third-party client).
/// </summary>
public class SessionDTO
{
    [Required, Description("Authorization id. Use it to revoke the session.")]
    public required string Id { get; init; }

    [Required, Description("OAuth client id of the app.")]
    public required string ClientId { get; init; }

    [Required, Description("Display name of the app.")]
    public required string ClientName { get; init; }

    [Required, Description("True for our own apps, false for third-party apps the user granted access to.")]
    public required bool FirstParty { get; init; }

    [Required, Description("True for the session the request itself was made with.")]
    public required bool Current { get; init; }

    [Required, Description("Granted scopes.")]
    public required IReadOnlyList<string> Scopes { get; init; }

    [Required, Description("When the session was created.")]
    public required DateTimeOffset CreatedAt { get; init; }

    [Description("When tokens were last issued for this session.")]
    public DateTimeOffset? LastActiveAt { get; init; }

    [Description("IP address of the sign-in.")]
    public string? IpAddress { get; init; }

    [Description("User agent of the sign-in.")]
    public string? UserAgent { get; init; }
}
