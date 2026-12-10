// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using KKApp.Identity.Abstractions;

// ============================================================================

namespace KKApp.Identity.Tests;

public class ApplicationPermissionsTests
{
    [Fact]
    public void Permissions_are_unique()
    {
        var count = ApplicationPermissions.All.Count;
        var distinct = ApplicationPermissions.All.Distinct().Count();
        Assert.Equal(count, distinct);
    }

    // [Theory]
    // [InlineData("projects:read", "View projects")]
    // [InlineData("projects:write", "Create and edit projects")]
    // [InlineData("cursus:graph:read", "View cursus graph")]
    // [InlineData("users:delete", "Delete users")]
    // [InlineData("offline_access", "Stay connected while you are away")]
    // public void Scopes_are_described(string scope, string expected)
    // {
    //     Assert.Equal(expected, PermissionDescriptions.Describe(scope));
    // }

    // [Fact]
    // public void Every_permission_has_a_description()
    // {
    //     foreach (var permission in ApplicationPermissions.All)
    //         Assert.False(string.IsNullOrWhiteSpace(PermissionDescriptions.Describe(permission)));
    // }
}
