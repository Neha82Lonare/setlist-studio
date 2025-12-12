using SetlistStudio.Core.Validation;
using System.ComponentModel.DataAnnotations;

namespace SetlistStudio.Core.Models;

/// <summary>
/// Request model for filtering and paginating setlists
/// Encapsulates all filtering, sorting, and pagination parameters following the documented filtering pattern
/// </summary>
public class SetlistFilterRequest
{
    /// <summary>
    /// Optional search term to filter by name or description
    /// </summary>
    [StringLength(200)]
    [SanitizedString(AllowHtml = false)]
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Optional venue filter
    /// </summary>
    [StringLength(200)]
    [SanitizedString(AllowHtml = false)]
    public string? Venue { get; set; }

    /// <summary>
    /// Minimum number of songs in setlist
    /// </summary>
    [Range(1, 500)]
    public int? MinSongs { get; set; }

    /// <summary>
    /// Maximum number of songs in setlist
    /// </summary>
    [Range(1, 500)]
    public int? MaxSongs { get; set; }

    /// <summary>
    /// Minimum total setlist duration in seconds
    /// </summary>
    [Range(1, 36000)]
    public int? MinDurationSeconds { get; set; }

    /// <summary>
    /// Maximum total setlist duration in seconds
    /// </summary>
    [Range(1, 36000)]
    public int? MaxDurationSeconds { get; set; }

    /// <summary>
    /// Performance date filter (start of date range)
    /// </summary>
    public DateTime? PerformanceDateFrom { get; set; }

    /// <summary>
    /// Performance date filter (end of date range)
    /// </summary>
    public DateTime? PerformanceDateTo { get; set; }

    /// <summary>
    /// Sort order for results (default: Name)
    /// </summary>
    public SetlistSortBy SortBy { get; set; } = SetlistSortBy.Name;

    /// <summary>
    /// Current page number (1-based, default: 1)
    /// </summary>
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Number of items per page (default: 20, max: 100)
    /// </summary>
    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
