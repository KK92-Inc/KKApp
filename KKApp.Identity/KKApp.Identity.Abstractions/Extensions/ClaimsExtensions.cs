// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.Security.Claims;

// ============================================================================

namespace KKApp.Identity.Abstractions.Extensions;

public static class ClaimsExtensions
{
    extension(ClaimsPrincipal principal)
    {
        public bool TryGetUserId(out Guid id)
        {
            return Guid.TryParse(principal.FindFirst("sub")?.Value, out id);
        }

        public Guid GetUserId()
        {
            var success = principal.TryGetUserId(out var id);
            return success ? id : throw new InvalidOperationException("Token has no user subject.");
        }

        public bool HasPermission(string permission)
        {
            return principal.HasClaim(IdentityDefaults.PermissionClaim, permission);
        }
    }
}