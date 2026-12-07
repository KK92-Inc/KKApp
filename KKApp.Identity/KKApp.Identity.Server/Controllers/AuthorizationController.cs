// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Identity.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;

// ============================================================================

namespace KKApp.Identity.Server.Controllers;

/// <summary>
/// Authenitcation & Autherization Endpoint controller.
/// </summary>
public class AuthorizationController(
    IOpenIddictApplicationManager applicationManager,
    IOpenIddictAuthorizationManager authorizationManager,
    IOpenIddictScopeManager scopeManager,
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager
) : Controller
{
    [IgnoreAntiforgeryToken]
    [HttpPost("~/connect/authorize"), HttpGet("~/connect/authorize")]
    public async Task<IActionResult> Authorize()
    {
        return Ok();
    }

    /// <summary>
    /// For when the user accepts a third party client.
    /// </summary>
    /// <returns></returns>
    [Authorize]
    [HttpPost("~/connect/authorize"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept()
    {
        return Ok();
    }

    /// <summary>
    /// For when the user denies
    /// </summary>
    /// <returns></returns>
    [Authorize]
    [HttpPost("~/connect/authorize"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Deny()
    {
        return Ok();
    }

}