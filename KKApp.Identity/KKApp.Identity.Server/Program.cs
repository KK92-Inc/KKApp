// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Identity.Abstractions;
using KKApp.Identity.Database;
using KKApp.Identity.Database.Extensions;
using KKApp.Identity.Domain;
using KKApp.Identity.Server;
using KKApp.Identity.Server.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using static OpenIddict.Abstractions.OpenIddictConstants;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults(false);
builder.AddNpgsqlDataSource("db");
builder.Services.AddIdentityDatabase();
// Razor Pages: login, 2FA, account. MVC views: only the two pages that belong to an OIDC endpoint (consent, logout).
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<TokenIdentityFactory>();
builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>(o =>
    {
        // Use OIDC claim names so Identity's principal flows into tokens untouched.
        o.ClaimsIdentity.UserNameClaimType = Claims.Name;
        o.ClaimsIdentity.UserIdClaimType = Claims.Subject;
        o.ClaimsIdentity.RoleClaimType = Claims.Role;
        o.ClaimsIdentity.EmailClaimType = Claims.Email;

        o.SignIn.RequireConfirmedEmail = true;
        o.User.RequireUniqueEmail = true;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Password.RequiredLength = 12;
    })
    .AddEntityFrameworkStores<IdentityDatabaseContext>()
    .AddDefaultTokenProviders();   // includes the TOTP authenticator provider

// The SSO session: this cookie lives on the IdP origin only.
builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "kkapp.sso";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.LoginPath = "/Account/Login";
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
});

builder.Services
    .AddDataProtection()
    .SetApplicationName("KKApp.Identity")
    .PersistKeysToDbContext<IdentityDatabaseContext>();

builder.Services.AddOpenIddict().AddServer(o =>
{
    o.SetAuthorizationEndpointUris("connect/authorize")
     .SetTokenEndpointUris("connect/token")
     .SetUserInfoEndpointUris("connect/userinfo")
     .SetRevocationEndpointUris("connect/revoke")
     .SetEndSessionEndpointUris("connect/logout");

    // Only what we need. No password / implicit / client-credentials flows.
    o.AllowAuthorizationCodeFlow().RequireProofKeyForCodeExchange()
     .AllowRefreshTokenFlow();

    // Standard scopes + every permission (third-party apps request permissions as scopes).
    o.RegisterScopes([.. Clients.StandardScopes, .. ApplicationPermissions.All]);
    o.SetAccessTokenLifetime(TimeSpan.FromMinutes(10));
    o.SetRefreshTokenLifetime(TimeSpan.FromDays(14));

    // Access tokens are signed JWTs (not encrypted) so the backend can validate them
    // with just the public keys from /.well-known/jwks, no shared secret, no call per request.
    o.DisableAccessTokenEncryption();

    // Refresh tokens are opaque references stored in the DB: revocable the moment you revoke them.
    o.UseReferenceRefreshTokens();

    var issuer = builder.Configuration["Identity:Issuer"];
    if (!string.IsNullOrWhiteSpace(issuer)) o.SetIssuer(new Uri(issuer));

    o.AddKeys(builder.Configuration, builder.Environment);

    o.UseAspNetCore()
     .EnableAuthorizationEndpointPassthrough()
     .EnableTokenEndpointPassthrough()
     .EnableUserInfoEndpointPassthrough()
     .EnableEndSessionEndpointPassthrough();
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

app.Run();
