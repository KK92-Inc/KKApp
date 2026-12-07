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
}
