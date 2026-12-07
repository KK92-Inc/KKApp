// ============================================================================
// W2Inc, Amsterdam 2023-2024, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// ============================================================================

namespace KKApp.Backend.Domain.Entities;

/// <summary>
/// A feature is a experimental feature that is being developed.
/// </summary>
[Table("tbl_user")]
[Index(nameof(Login), IsUnique = true)]
[Index(nameof(Login), nameof(Display))]
public class User : BaseEntity
{
    [Column("login")]
    public required string Login { get; set; }

    [Column("display")]
    public string? Display { get; set; }

    [Column("first_name")]
    public required string FirstName { get; set; }

    [Column("last_name")]
    public required string LastName { get; set; }

    /// <summary>
    /// The 
    /// </summary>
    [Column("email")]
    public required string Email { get; set; }

    [Column("avatar_url")]
    public string? AvatarUrl { get; set; }

    [Column("kickoff_id")]
    public Guid? KickoffId { get; set; }

    // [Column("role")]
    // public UserRole Role { get; set; }

    // public virtual Kickoff? Kickoff { get; set; }

    // public virtual Details? Details { get; set; }

    //= Relations =//

    // public virtual ICollection<SshKey> SshKeys { get; set; }

    // public virtual ICollection<Event> Events { get; set; }
}