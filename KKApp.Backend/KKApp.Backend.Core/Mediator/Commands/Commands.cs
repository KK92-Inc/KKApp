// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================
// Common purpose commands
// ============================================================================

using KKApp.Backend.Core.Query;

// ============================================================================

namespace KKApp.Backend.Core.Mediator.Commands;

/// <summary>
/// Find this entity via it's ID.
/// </summary>
public abstract record FindEntityCommand
{
    public required Guid Id { get; init; }
}

/// <summary>
/// Get a page of this entity.
/// </summary>
public abstract record PaginateEntityCommand
{
    public required ISorting Sorting { get; init; }
    public required IPagination Pagination { get; init; }
}