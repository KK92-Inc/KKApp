
// ============================================================================
// W2Inc, Amsterdam 2023-2024, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using KKApp.Backend.Domain;

namespace KKApp.Backend.Models;

// ============================================================================

/// <summary>
/// Base shape of any sort of response related to an entity.
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class BaseEntityDTO<T> where T : BaseEntity
{
    protected BaseEntityDTO() { }

    protected BaseEntityDTO(T entity)
    {
        Id = entity.Id;
        CreatedAt = entity.CreatedAt;
        UpdatedAt = entity.UpdatedAt;
    }

    [JsonPropertyOrder(-3), Required]
    public Guid Id { get; set; }

    [JsonPropertyOrder(-2), Required]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyOrder(-1), Required]
    public DateTimeOffset UpdatedAt { get; set; }
}