using FileOrganizer.Domain.Files;

namespace FileOrganizer.Application.Scanning;

/// <summary>
/// Describes metadata and extension-based classification collected during a read-only scan.
/// </summary>
/// <param name="FullPath">The normalized full path to the file.</param>
/// <param name="SizeBytes">The file size in bytes.</param>
/// <param name="LastModifiedUtc">The file's last-modified timestamp in UTC.</param>
/// <param name="Classification">The extension and category assigned from the file name only.</param>
public sealed record ScannedFile(
    string FullPath,
    long SizeBytes,
    DateTime LastModifiedUtc,
    FileTypeClassification Classification);
