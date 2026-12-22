using FileOrganizer.Application.Configuration;
using Xunit;

namespace FileOrganizer.UnitTests.Configuration;

public sealed class FileOrganizerOptionsTests
{
    [Fact]
    public void DefaultScanPathIsUnsetUntilConfigured()
    {
        var options = new FileOrganizerOptions();

        Assert.Null(options.DefaultScanPath);
    }
}
