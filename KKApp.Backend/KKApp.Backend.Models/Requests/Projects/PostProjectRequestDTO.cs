// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace KKApp.Backend.Models.Requests.Projects;

// ============================================================================

/// <summary>
/// Request DTO for creating a new project.
/// </summary>
public class PostProjectRequestDTO
{
    [Required, StringLength(256, MinimumLength = 1)]
    [Description("The name of the project.")]
    public required string Name { get; init; }

    [Required, StringLength(2048, MinimumLength = 1)]
    [Description("Optional description of the project.")]
    public required string Description { get; init; }

    [Required, Description("Indicates whether the project is currently active.")]
    public bool Enabled { get; init; }

    [Required, Description("Indicates whether the project is currently public.")]
    public bool Public { get; init; }

    [Required, Range(1, 10)]
    [Description("The maximum number of members allowed in the project.")]
    public int MaxMembers { get; init; }

    // [Required, RequiresFile("README.md", ErrorMessage = "README.md is required to be present.")]
    // [Description("The initial projet commit.")]
    // public required PostCommitDTO Commit { get; init; }
}