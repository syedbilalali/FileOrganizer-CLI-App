using System.Runtime.CompilerServices;
using FileOrganizer.Application.Scanning;
using Xunit;

namespace FileOrganizer.UnitTests.Scanning;

public sealed class ScanDriveUseCaseTests
{
    [Fact]
    public async Task ScanAsyncNormalizesDriveAndForwardsRootDepthAndCancellation()
    {
        var resolver = new RecordingDriveRootResolver("C:\\TestDrive");
        var scanner = new RecordingFileScanner();
        var useCase = new ScanDriveUseCase(resolver, scanner);
        using var cancellationSource = new CancellationTokenSource();

        await foreach (ScannedFile _ in useCase.ScanAsync("d:\\", 2, cancellationSource.Token))
        {
        }

        Assert.Equal("D:", resolver.ResolvedDriveName);
        Assert.Equal("C:\\TestDrive", scanner.RootPath);
        Assert.Equal(2, scanner.MaximumDepth);
        Assert.Equal(cancellationSource.Token, scanner.CancellationToken);
    }

    [Theory]
    [InlineData("")]
    [InlineData("folder")]
    [InlineData("D:\\folder")]
    [InlineData("DD:")]
    public void ScanAsyncRejectsInvalidDriveName(string driveName)
    {
        var resolver = new RecordingDriveRootResolver("C:\\TestDrive");
        var useCase = new ScanDriveUseCase(resolver, new RecordingFileScanner());

        Assert.Throws<ArgumentException>(() => useCase.ScanAsync(driveName, 0));
        Assert.Null(resolver.ResolvedDriveName);
    }

    [Fact]
    public void ScanAsyncRejectsNegativeDepth()
    {
        var resolver = new RecordingDriveRootResolver("C:\\TestDrive");
        var useCase = new ScanDriveUseCase(resolver, new RecordingFileScanner());

        Assert.Throws<ArgumentOutOfRangeException>(() => useCase.ScanAsync("C", -1));
        Assert.Null(resolver.ResolvedDriveName);
    }

    private sealed class RecordingDriveRootResolver(string rootPath) : IDriveRootResolver
    {
        public string? ResolvedDriveName { get; private set; }

        public string ResolveDriveRoot(string driveName)
        {
            ResolvedDriveName = driveName;
            return rootPath;
        }
    }

    private sealed class RecordingFileScanner : IFileScanner
    {
        public string? RootPath { get; private set; }

        public int MaximumDepth { get; private set; }

        public CancellationToken CancellationToken { get; private set; }

        public IAsyncEnumerable<ScannedFile> ScanAsync(
            string rootPath,
            int maximumDepth,
            CancellationToken cancellationToken = default)
        {
            RootPath = rootPath;
            MaximumDepth = maximumDepth;
            CancellationToken = cancellationToken;
            return EmptyFiles(cancellationToken);
        }

        private static async IAsyncEnumerable<ScannedFile> EmptyFiles(
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
            cancellationToken.ThrowIfCancellationRequested();
            yield break;
        }
    }
}
