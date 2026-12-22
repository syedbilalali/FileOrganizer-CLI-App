namespace FileOrganizer.Application.Scanning;

/// <summary>
/// Resolves a user-selected drive name to its root directory.
/// </summary>
public interface IDriveRootResolver
{
    /// <summary>
    /// Resolves a normalized drive name such as <c>C:</c> to its root path.
    /// </summary>
    /// <param name="driveName">A validated drive name.</param>
    /// <returns>The full path to the drive root.</returns>
    string ResolveDriveRoot(string driveName);
}
