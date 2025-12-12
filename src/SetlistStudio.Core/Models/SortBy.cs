namespace SetlistStudio.Core.Models;

/// <summary>
/// Enumeration for song sorting options
/// Provides standardized sorting criteria for song queries
/// </summary>
public enum SortBy
{
    /// <summary>
    /// Sort by artist name (primary), then title (secondary)
    /// </summary>
    Artist = 0,

    /// <summary>
    /// Sort by genre (primary), then artist (secondary)
    /// </summary>
    Genre = 1,

    /// <summary>
    /// Sort by creation date in descending order (newest first)
    /// </summary>
    CreatedAt = 2,

    /// <summary>
    /// Sort by BPM/tempo in ascending order
    /// </summary>
    Bpm = 3,

    /// <summary>
    /// Sort by title in ascending order
    /// </summary>
    Title = 4,

    /// <summary>
    /// Sort by modification date in descending order (most recently updated first)
    /// </summary>
    UpdatedAt = 5,

    /// <summary>
    /// Sort by difficulty rating in ascending order
    /// </summary>
    Difficulty = 6
}
