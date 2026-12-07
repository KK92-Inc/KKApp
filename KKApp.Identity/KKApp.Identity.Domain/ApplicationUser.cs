// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.AspNetCore.Identity;

// ============================================================================

namespace KKApp.Identity.Domain;

/// <summary>
/// The account: credentials, 2FA and the profile data the identity provider needs to
/// issue tokens. <see cref="IdentityUser{TKey}.UserName"/> is the login.
/// <para>
/// The backend keeps its own <c>User</c> (domain profile) whose <c>Id</c> is the same Guid.
/// </para>
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public ApplicationUser() => Id = Guid.CreateVersion7();

    public string? DisplayName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? AvatarUrl { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
