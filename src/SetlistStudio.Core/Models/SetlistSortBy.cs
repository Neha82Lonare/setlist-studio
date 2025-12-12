namespace SetlistStudio.Core.Models;

/// <summary>
/// Enumeration for setlist sorting options
/// Provides standardized sorting criteria for setlist queries following the documented filtering pattern
/// </summary>
public enum SetlistSortBy
{
    /// <summary>
    /// Sort by setlist name in ascending order
    /// </summary>
    Name = 0,

    /// <summary>
    /// Sort by performance date in descending order (upcoming first)
    /// </summary>
    PerformanceDate = 1,

    /// <summary>
    /// Sort by creation date in descending order (newest first)
    /// </summary>
    CreatedAt = 2,

    /// <summary>
    /// Sort by total setlist duration in ascending order
    /// </summary>
    Duration = 3,

    /// <summary>
    /// Sort by number of songs in ascending order
    /// </summary>
    SongCount = 4,

    /// <summary>
    /// Sort by venue name in ascending order
    /// </summary>
    Venue = 5,

    /// <summary>
    /// Sort by modification date in descending order (most recently updated first)
    /// </summary>
    UpdatedAt = 6
}
