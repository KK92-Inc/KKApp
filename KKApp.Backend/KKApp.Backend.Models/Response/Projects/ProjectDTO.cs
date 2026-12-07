// ============================================================================
// Copyright (c) 2026 - W2Inc, All Rights Reserved.
// See README.md in the project root for license information.
// ============================================================================

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using KKApp.Backend.Domain.Entities;
using KKApp.Backend.Models;

// ============================================================================

namespace KKApp.Backend.Models.Response.Projects;

public class ProjectDTO : BaseEntityDTO<Project>
{
    public ProjectDTO() { }

    public ProjectDTO(Project project) : base(project)
    {
        Name = project.Name;
        Description = project.Description;
        Thumbnail = project.ThumbnailUrl;
        Enabled = project.Enabled;
        Public = project.Public;
        Deprecated = project.Deprecated;
        MaxMembers = project.MaxMembers;
    }

    [Required, Description("The display name of the project.")]
    public string Name { get; set; } = null!;

    [Required, Description("A detailed description of the project's purpose or contents.")]
    public string Description { get; set; } = null!;

    [Required, Description("The URL to the image containing the thumbnail of the project.")]
    public string? Thumbnail { get; set; }

    [Required, Description("Indicates whether the project is currently enabled.")]
    public bool Enabled { get; set; }

    [Required, Description("Indicates whether the project is publicly visible.")]
    public bool Public { get; set; }

    [Required, Description("Indicates whether the project has been deprecated.")]
    public bool Deprecated { get; set; }

    [Required, Description("Indicates how many .")]
    public int MaxMembers { get; set; }

    public static implicit operator ProjectDTO?(Project? project) => project is null ? null : new(project);
}