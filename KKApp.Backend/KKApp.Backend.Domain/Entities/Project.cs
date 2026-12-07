// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// ============================================================================

namespace KKApp.Backend.Domain.Entities;

/// <summary>
/// A project to lay out the task for a user.
/// In other words: A template for <see cref="Users.UserProject"/> instances.
/// </summary>
[Table("tbl_projects")]
[Index(nameof(Name))]
public class Project : BaseEntity
{
    [Column("name"), StringLength(255)]
    public required string Name { get; set; }

    [Column("description"), StringLength(2048)]
    public required string Description { get; set; }

    /// <summary>
    /// Optional thumbnail to visually enhance the project presentation.
    /// </summary>
    [Column("thumbnail_url")]
    public string? ThumbnailUrl { get; set; }

    /// <summary>
    /// If true, enables a user to subscribe to create a
    /// <see cref="Users.UserProject"/> instance.
    /// </summary>
    [Column("Enabled")]
    public bool Enabled { get; set; }

    /// <summary>
    /// If true, this entity can be queried via pagination.
    /// </summary>
    [Column("public")]
    public bool Public { get; set; }

    /// <summary>
    /// Is this project deprecated ? Entails that it does not accept
    /// new subscriptions or updates etc.
    /// </summary>
    [Column("deprecated")]
    public bool Deprecated { get; set; }

    /// <summary>
    /// Limit the amount of users that can partake in this project session.
    /// </summary>
    [Column("max_members")]
    public int MaxMembers { get; set; }

    // [Column("git_id")]
    // public Guid GitId { get; set; }

    // [ForeignKey(nameof(GitId))]
    // public virtual GitInfo Git { get; set; }

    // [Column("workspace_id")]
    // public Guid WorkspaceId { get; set; }

    // [ForeignKey(nameof(WorkspaceId))]
    // public virtual Workspace Workspace { get; set; }
}