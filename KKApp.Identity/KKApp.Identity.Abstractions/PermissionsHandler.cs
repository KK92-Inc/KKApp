// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Identity.Abstractions.Extensions;
using Microsoft.AspNetCore.Authorization;

// ============================================================================

namespace KKApp.Identity.Abstractions;

/// <summary>
/// Requirement to clarify that this action requires this permission.
/// Multiple can be added to a method to say "You need X and Y".
/// </summary>
/// <param name="Permission"></param>
public sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;

/// <summary>
/// Handles the verification of if the incoming request has the permission.
/// </summary>
public sealed class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement
    )
    {
        if (context.User.HasPermission(requirement.Permission))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}