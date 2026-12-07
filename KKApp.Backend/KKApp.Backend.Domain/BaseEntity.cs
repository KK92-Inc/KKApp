// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// ============================================================================

namespace KKApp.Backend.Domain;

/// <summary>
/// Base entity for all entities in the system.
/// </summary>
public abstract class BaseEntity : BaseTimestampEntity
{
    /// <summary>
    /// Base Key for the entity.
    /// </summary>
    [Column("id", Order = 0), Key]
    public Guid Id { get; set; } = Guid.CreateVersion7();
}