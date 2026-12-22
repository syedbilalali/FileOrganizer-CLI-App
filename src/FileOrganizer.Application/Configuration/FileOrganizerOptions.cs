namespace FileOrganizer.Application.Configuration;

/// <summary>
/// Represents application settings loaded from configuration.
/// </summary>
public sealed class FileOrganizerOptions
{
    /// <summary>
    /// Gets the configuration section name.
    /// </summary>
    public const string SectionName = "FileOrganizer";

    /// <summary>
    /// Gets or initializes the optional default scan path.
    /// </summary>
    public string? DefaultScanPath { get; init; }
}
