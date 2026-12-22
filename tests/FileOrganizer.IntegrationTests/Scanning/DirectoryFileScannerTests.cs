using FileOrganizer.Application.Scanning;
using FileOrganizer.Domain.Files;
using FileOrganizer.Infrastructure.Scanning;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace FileOrganizer.IntegrationTests.Scanning;

public sealed class DirectoryFileScannerTests
{
    [Fact]
    public async Task ScanAsyncReturnsOnlyFilesWithinRequestedDepthWithoutChangingFiles()
    {
        string root = Path.Combine(Path.GetTempPath(), $"FileOrganizerScan-{Guid.NewGuid():N}");
        string childDirectory = Path.Combine(root, "child");
        string grandchildDirectory = Path.Combine(childDirectory, "grandchild");
        Directory.CreateDirectory(grandchildDirectory);

        string rootFile = Path.Combine(root, "root.pdf");
        string childFile = Path.Combine(childDirectory, "child.png");
        string grandchildFile = Path.Combine(grandchildDirectory, "grandchild.vendorFormat");
        await File.WriteAllTextAsync(rootFile, "root");
        await File.WriteAllTextAsync(childFile, "child");
        await File.WriteAllTextAsync(grandchildFile, "grandchild");

        try
        {
            var scanner = new DirectoryFileScanner(NullLogger<DirectoryFileScanner>.Instance);

            List<ScannedFile> depthZero = await CollectAsync(scanner.ScanAsync(root, 0));
            List<ScannedFile> depthOne = await CollectAsync(scanner.ScanAsync(root, 1));
            List<ScannedFile> depthTwo = await CollectAsync(scanner.ScanAsync(root, 2));

            Assert.Equal([Path.GetFullPath(rootFile)], depthZero.Select(file => file.FullPath));
            Assert.Equal(
                new[] { Path.GetFullPath(rootFile), Path.GetFullPath(childFile) }.Order(StringComparer.Ordinal),
                depthOne.Select(file => file.FullPath).Order(StringComparer.Ordinal));
            Assert.All(depthOne, file => Assert.True(file.SizeBytes > 0));
            Assert.Contains(depthOne, file => file.Classification == new FileTypeClassification(".pdf", FileCategory.DocumentsAndEbooks));
            Assert.Contains(depthOne, file => file.Classification == new FileTypeClassification(".png", FileCategory.Images));
            Assert.Contains(depthTwo, file => file.Classification == new FileTypeClassification(".vendorformat", FileCategory.Other));
            Assert.True(File.Exists(rootFile));
            Assert.True(File.Exists(childFile));
            Assert.True(File.Exists(grandchildFile));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task ScanAsyncThrowsForMissingRoot()
    {
        string missingRoot = Path.Combine(Path.GetTempPath(), $"FileOrganizerMissing-{Guid.NewGuid():N}");
        var scanner = new DirectoryFileScanner(NullLogger<DirectoryFileScanner>.Instance);

        await Assert.ThrowsAsync<DirectoryNotFoundException>(async () =>
        {
            await foreach (ScannedFile _ in scanner.ScanAsync(missingRoot, 0))
            {
            }
        });
    }

    [Fact]
    public async Task ScanAsyncHonorsCancellation()
    {
        string root = Path.Combine(Path.GetTempPath(), $"FileOrganizerCancelled-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();
        var scanner = new DirectoryFileScanner(NullLogger<DirectoryFileScanner>.Instance);

        try
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                await foreach (ScannedFile _ in scanner.ScanAsync(root, 0, cancellationSource.Token))
                {
                }
            });
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static async Task<List<ScannedFile>> CollectAsync(IAsyncEnumerable<ScannedFile> files)
    {
        var results = new List<ScannedFile>();
        await foreach (ScannedFile file in files)
        {
            results.Add(file);
        }

        return results;
    }
}
