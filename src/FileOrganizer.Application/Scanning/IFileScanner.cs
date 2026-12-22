namespace FileOrganizer.Application.Scanning;

/// <summary>
/// Enumerates file metadata beneath a directory without modifying the file system.
/// </summary>
public interface IFileScanner
{
    /// <summary>
    /// Scans a directory and its descendants up to the specified directory depth.
    /// </summary>
    /// <param name="rootPath">The root directory to scan.</param>
    /// <param name="maximumDepth">The maximum number of child-directory levels to visit.</param>
    /// <param name="cancellationToken">A token used to cancel enumeration.</param>
    /// <returns>Files discovered by the scan.</returns>
    IAsyncEnumerable<ScannedFile> ScanAsync(
        string rootPath,
        int maximumDepth,
        CancellationToken cancellationToken = default);
}
