using FileOrganizer.Application.Scanning;

namespace FileOrganizer.Infrastructure.Scanning;

/// <summary>
/// Resolves a drive letter to an available local drive root.
/// </summary>
public sealed class DriveRootResolver : IDriveRootResolver
{
    /// <inheritdoc />
    public string ResolveDriveRoot(string driveName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(driveName);

        string normalizedName = driveName.Trim().ToUpperInvariant();
        if (normalizedName.Length != 2 || normalizedName[1] != ':' || !char.IsAsciiLetter(normalizedName[0]))
        {
            throw new ArgumentException("Enter a drive letter such as C or C:.", nameof(driveName));
        }

        string expectedRoot = $"{normalizedName}\\";
        DriveInfo? drive = DriveInfo.GetDrives()
            .FirstOrDefault(candidate => string.Equals(candidate.Name, expectedRoot, StringComparison.OrdinalIgnoreCase));

        if (drive is null)
        {
            throw new DriveNotFoundException($"Drive '{normalizedName}' was not found.");
        }

        if (!drive.IsReady)
        {
            throw new IOException($"Drive '{normalizedName}' is not ready.");
        }

        return Path.GetFullPath(drive.RootDirectory.FullName);
    }
}
