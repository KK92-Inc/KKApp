// ============================================================================
// W2Inc, Amsterdam 2025, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

using KKApp.Backend.Core.Query;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

// ============================================================================

namespace KKApp.Backend.API.Params;

/// <summary>
/// Pagination parameters
/// </summary>
public class Pagination : IPagination
{
    private const int c_MaxPageSize = 50;

    private int _size = 30;
    private int _page = 0;

    /// <summary>
    /// The page index (0-based).
    /// </summary>
    [Range(0, int.MaxValue)]
    [FromQuery(Name = "page[index]")]
    [Description("The 0-based page index")]
    public int Page
    {
        get => _page;
        set => _page = Math.Max(0, value);
    }

    /// <summary>
    /// How many items per page.
    /// </summary>
    [Range(1, c_MaxPageSize)]
    [FromQuery(Name = "page[size]")]
    [Description("The amount of results per page")]
    public int Size
    {
        get => _size;
        set => _size = Math.Min(c_MaxPageSize, Math.Max(1, value));
    }
}