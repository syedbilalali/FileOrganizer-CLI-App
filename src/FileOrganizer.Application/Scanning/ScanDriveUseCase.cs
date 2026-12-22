namespace FileOrganizer.Application.Scanning;

/// <summary>
/// Coordinates a read-only scan of a user-selected drive.
/// </summary>
public sealed class ScanDriveUseCase
{
    private readonly IDriveRootResolver _driveRootResolver;
    private readonly IFileScanner _fileScanner;

    /// <summary>
    /// Initializes a new instance of the <see cref="ScanDriveUseCase"/> class.
    /// </summary>
    public ScanDriveUseCase(IDriveRootResolver driveRootResolver, IFileScanner fileScanner)
    {
        _driveRootResolver = driveRootResolver;
        _fileScanner = fileScanner;
    }

    /// <summary>
    /// Scans a drive to a maximum directory depth without changing files.
    /// </summary>
    /// <param name="driveName">A drive letter such as <c>D</c>, <c>D:</c>, or <c>D:\</c>.</param>
    /// <param name="maximumDepth">The maximum number of child-directory levels to visit. Zero scans only the drive root.</param>
    /// <param name="cancellationToken">A token used to cancel enumeration.</param>
    /// <returns>File metadata discovered by the scan.</returns>
    public IAsyncEnumerable<ScannedFile> ScanAsync(
        string driveName,
        int maximumDepth,
        CancellationToken cancellationToken = default)
    {
        if (maximumDepth < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumDepth), "Depth must be zero or greater.");
        }

        string normalizedDriveName = NormalizeDriveName(driveName);
        string rootPath = _driveRootResolver.ResolveDriveRoot(normalizedDriveName);
        return _fileScanner.ScanAsync(rootPath, maximumDepth, cancellationToken);
    }

    private static string NormalizeDriveName(string driveName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(driveName);

        string value = driveName.Trim();
        if (value.Length == 2 && value[1] == ':')
        {
            value = value[..1];
        }
        else if (value.Length == 3 && value[1] == ':' && (value[2] == '\\' || value[2] == '/'))
        {
            value = value[..1];
        }

        if (value.Length != 1 || !char.IsAsciiLetter(value[0]))
        {
            throw new ArgumentException("Enter a drive letter such as C or C:.", nameof(driveName));
        }

        return $"{char.ToUpperInvariant(value[0])}:";
    }
}
