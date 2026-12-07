// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Identity.Abstractions;
using KKApp.Identity.Domain;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KKApp.Identity.Database;

/// <summary>
/// Everything the identity provider stores, in the <c>identity</c> schema of the shared database:
/// ASP.NET Identity (users, roles, claims, 2FA), OpenIddict (applications, authorizations,
/// tokens, scopes) and the Data Protection keys.
/// <para>
/// Owned by the IdP: only <c>KKApp.Migrations</c> applies its migrations. Other apps (the backend)
/// reference this type to <b>query</b>; mutate through <c>UserManager</c> / the OpenIddict managers,
/// not by writing DbSets directly.
/// </para>
/// </summary>
public class IdentityDatabaseContext(DbContextOptions<IdentityDatabaseContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options), IDataProtectionKeyContext
{
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema(IdentityDefaults.Schema);

        // Friendlier names than AspNet*. OpenIddict tables keep their default names.
        builder.Entity<ApplicationUser>().ToTable("users");
        builder.Entity<ApplicationRole>().ToTable("roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("user_roles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");
        builder.Entity<DataProtectionKey>().ToTable("data_protection_keys");
    }
}
