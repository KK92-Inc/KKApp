// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;

using KKApp.Identity.Abstractions;
using KKApp.Identity.Abstractions.Extensions;
using KKApp.Identity.Database.Extensions;

// ============================================================================

namespace KKApp.Backend.API.Extensions;

public static class IdentityExtensions
{
    extension(WebApplicationBuilder builder)
    {
        /// <summary>
        /// Connects the backend to the identity provider:
        /// <list type="bullet">
        /// <item>Validates the JWT access tokens against the IdP's published keys (no shared secret).</item>
        /// <item>Registers one authorization policy per permission, so <c>[Authorize(Policy = ApplicationPermissions.X)]</c> works.</item>
        /// <item>Gives access to the identity database and the OpenIddict managers, used by the sessions API.</item>
        /// </list>
        /// Configure the IdP address with <c>Identity:Issuer</c>.
        /// </summary>
        public WebApplicationBuilder AddIdentityIntegration()
        {
            // For testing we don't connect to postgres or an IdP.
            if (builder.Environment.IsEnvironment("Testing"))
                return builder;

            var issuer = builder.Configuration["Identity:Issuer"];
            if (string.IsNullOrWhiteSpace(issuer))
                throw new InvalidOperationException("Identity:Issuer must be configured (the base URL of KKApp.Identity.Server).");

            builder.AddNpgsqlDataSource("db");
            builder.Services.AddIdentityDatabase();
            builder.Services.AddKKAppPermissions();

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.Authority = issuer;
                    // Keep claim names as issued ("sub", "permission", ...) instead of the legacy .NET mapping.
                    o.MapInboundClaims = false;
                    o.TokenValidationParameters.ValidAudience = IdentityDefaults.Audience;
                    o.TokenValidationParameters.ValidTypes = ["at+jwt"];
                    o.TokenValidationParameters.NameClaimType = "name";
                    o.TokenValidationParameters.RoleClaimType = "role";
                });

            return builder;
        }
    }
}
