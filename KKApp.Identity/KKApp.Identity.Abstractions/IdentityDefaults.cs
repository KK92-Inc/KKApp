// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

namespace KKApp.Identity.Abstractions;

/// <summary>
/// Values the identity provider and every resource server (the backend) must agree on.
/// </summary>
public static class IdentityDefaults
{
    /// <summary>
    /// Postgres schema that owns every identity table.
    /// </summary>
    public const string Schema = "identity";

    /// <summary>
    /// The <c>aud</c> claim of access tokens.
    /// Resource servers must validate it.
    /// </summary>
    public const string Audience = "kkapp-api";

    /// <summary>
    /// Claim type used for fine grained <see cref="Permissions"/>.
    /// </summary>
    public const string PermissionClaim = "permission";

    /// <summary>
    /// Scope that first-party clients request to get the user's full permission set.
    /// </summary>
    public const string ApiScope = "api";

    /// <summary>
    /// Client id of the first-party app.
    /// </summary>
    public const string ClientId = "kkapp-frontend";

    /// <summary>
    /// Name of the administrator role.
    /// </summary>
    public const string AdminRole = "staff";

    /// <summary>
    /// Name of the basic user role.
    /// </summary>
    public const string UserRole = "student";
}
