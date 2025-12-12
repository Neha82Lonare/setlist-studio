using SetlistStudio.Core.Validation;
using System.ComponentModel.DataAnnotations;

namespace SetlistStudio.Core.Models;

/// <summary>
/// Request model for filtering and paginating songs
/// Encapsulates all filtering, sorting, and pagination parameters
/// </summary>
public class SongFilterRequest
{
    /// <summary>
    /// Optional search term to filter by title, artist, or album
    /// </summary>
    [StringLength(200)]
    [SanitizedString(AllowHtml = false)]
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Optional genre filter (exact match)
    /// </summary>
    [StringLength(50)]
    [SanitizedString(AllowHtml = false)]
    public string? Genre { get; set; }

    /// <summary>
    /// Optional multiple genres filter (any of these genres)
    /// </summary>
    public List<string>? Genres { get; set; }

    /// <summary>
    /// Optional tags filter (comma-separated)
    /// </summary>
    [StringLength(500)]
    [SanitizedString(AllowHtml = false)]
    public string? Tags { get; set; }

    /// <summary>
    /// Minimum BPM filter (inclusive)
    /// </summary>
    [Range(1, 250)]
    public int? MinBpm { get; set; }

    /// <summary>
    /// Maximum BPM filter (inclusive)
    /// </summary>
    [Range(1, 250)]
    public int? MaxBpm { get; set; }

    /// <summary>
    /// Minimum difficulty rating filter (1-5)
    /// </summary>
    [Range(1, 5)]
    public int? MinDifficulty { get; set; }

    /// <summary>
    /// Maximum difficulty rating filter (1-5)
    /// </summary>
    [Range(1, 5)]
    public int? MaxDifficulty { get; set; }

    /// <summary>
    /// Musical key filter
    /// </summary>
    [StringLength(10)]
    [MusicalKey]
    public string? MusicalKey { get; set; }

    /// <summary>
    /// Sort order for results (default: Artist)
    /// </summary>
    public SortBy SortBy { get; set; } = SortBy.Artist;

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
