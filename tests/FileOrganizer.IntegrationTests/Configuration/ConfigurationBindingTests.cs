using FileOrganizer.Application.Configuration;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace FileOrganizer.IntegrationTests.Configuration;

public sealed class ConfigurationBindingTests
{
    [Fact]
    public void FileOrganizerSettingsBindFromConfiguration()
    {
        var values = new Dictionary<string, string?>
        {
            [$"{FileOrganizerOptions.SectionName}:DefaultScanPath"] = "C:\\OrganizerInput"
        };
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        FileOrganizerOptions options = configuration
            .GetSection(FileOrganizerOptions.SectionName)
            .Get<FileOrganizerOptions>()!;

        Assert.Equal("C:\\OrganizerInput", options.DefaultScanPath);
    }
}
