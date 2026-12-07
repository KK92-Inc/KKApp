// ============================================================================
// W2Inc, Amsterdam 2023-2024, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

using KKApp.Backend.Domain.Enums;

// ============================================================================

namespace KKApp.Backend.Domain.Entities;

[Table("tbl_notification")]
[Index(nameof(NotifiableId), nameof(ReadAt))]
public class Notification : BaseEntity
{
    public Notification()
    {
        ReadAt = null;
        Descriptor = default;
        ResourceId = null;
    }

    [Column("descriptor")]
    public NotificationType Descriptor { get; set; }

    [Column("read_at")]
    public DateTimeOffset? ReadAt { get; set; }

    [Column("notifiable_id")]
    public Guid NotifiableId { get; set; }

    [Column("resource_id")]
    public Guid? ResourceId { get; set; }

    [Column("data", TypeName = "json")]
    public required string Data { get; set; }
}