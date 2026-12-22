using System.Runtime.CompilerServices;
using FileOrganizer.Application.Scanning;
using FileOrganizer.Domain.Files;
using Microsoft.Extensions.Logging;

namespace FileOrganizer.Infrastructure.Scanning;

/// <summary>
/// Scans directories using the local file system without following reparse points.
/// </summary>
public sealed class DirectoryFileScanner(ILogger<DirectoryFileScanner> logger) : IFileScanner
{
    /// <inheritdoc />
    public async IAsyncEnumerable<ScannedFile> ScanAsync(
        string rootPath,
        int maximumDepth,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootPath);
        ArgumentOutOfRangeException.ThrowIfNegative(maximumDepth);

        string normalizedRoot = Path.GetFullPath(rootPath);
        if (!Directory.Exists(normalizedRoot))
        {
            throw new DirectoryNotFoundException($"Scan root '{normalizedRoot}' does not exist or is not a directory.");
        }

        var pendingDirectories = new Stack<(string Path, int Depth)>();
        pendingDirectories.Push((normalizedRoot, 0));
        int filesSinceYield = 0;

        while (pendingDirectories.TryPop(out (string Path, int Depth) current))
        {
            cancellationToken.ThrowIfCancellationRequested();

            FileAttributes directoryAttributes;
            try
            {
                directoryAttributes = File.GetAttributes(current.Path);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                logger.LogWarning(exception, "Could not inspect directory {DirectoryPath}", current.Path);
                continue;
            }

            if ((directoryAttributes & FileAttributes.ReparsePoint) != 0)
            {
                logger.LogDebug("Skipping reparse point directory {DirectoryPath}", current.Path);
                continue;
            }

            IEnumerator<string> entries;
            try
            {
                entries = Directory.EnumerateFileSystemEntries(current.Path).GetEnumerator();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                logger.LogWarning(exception, "Could not enumerate directory {DirectoryPath}", current.Path);
                continue;
            }

            try
            {
                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    bool hasEntry;
                    try
                    {
                        hasEntry = entries.MoveNext();
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        logger.LogWarning(exception, "Directory enumeration stopped for {DirectoryPath}", current.Path);
                        break;
                    }

                    if (!hasEntry)
                    {
                        break;
                    }

                    string entryPath = entries.Current;
                    FileAttributes attributes;
                    try
                    {
                        attributes = File.GetAttributes(entryPath);
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        logger.LogWarning(exception, "Could not read file system entry {EntryPath}", entryPath);
                        continue;
                    }

                    if ((attributes & FileAttributes.ReparsePoint) != 0)
                    {
                        logger.LogDebug("Skipping reparse point {EntryPath}", entryPath);
                        continue;
                    }

                    if ((attributes & FileAttributes.Directory) != 0)
                    {
                        if (current.Depth < maximumDepth)
                        {
                            pendingDirectories.Push((entryPath, current.Depth + 1));
                        }

                        continue;
                    }

                    ScannedFile file;
                    try
                    {
                        var fileInfo = new FileInfo(entryPath);
                        file = new ScannedFile(
                            Path.GetFullPath(fileInfo.FullName),
                            fileInfo.Length,
                            fileInfo.LastWriteTimeUtc,
                            WindowsFileExtensionCatalog.ClassifyFileName(fileInfo.Name));
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        logger.LogWarning(exception, "Could not read file metadata for {EntryPath}", entryPath);
                        continue;
                    }

                    yield return file;

                    if (++filesSinceYield == 64)
                    {
                        filesSinceYield = 0;
                        await Task.Yield();
                    }
                }
            }
            finally
            {
                entries.Dispose();
            }
        }
    }
}
