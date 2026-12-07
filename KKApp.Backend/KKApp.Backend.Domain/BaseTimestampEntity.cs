// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.ComponentModel.DataAnnotations.Schema;

// ============================================================================

namespace KKApp.Backend.Domain;

/// <summary>
/// Base entity which provides timestamp properties for all entities.
/// </summary>
public abstract class BaseTimestampEntity
{
    /// <summary>
    /// Created at timestamp.
    /// </summary>
    [Column("created_at", Order = 255)]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Updated at timestamp.
    /// </summary>
    [Column("updated_at", Order = 256)]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}