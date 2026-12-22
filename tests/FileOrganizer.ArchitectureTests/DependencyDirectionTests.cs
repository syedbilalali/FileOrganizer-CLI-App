using System.Xml.Linq;
using Xunit;

namespace FileOrganizer.ArchitectureTests;

public sealed class DependencyDirectionTests
{
    [Fact]
    public void ProjectReferencesRespectCleanArchitecture()
    {
        Assert.Empty(ReadProjectReferences("src/FileOrganizer.Domain/FileOrganizer.Domain.csproj"));
        Assert.Equal(
            ["FileOrganizer.Domain"],
            ReadProjectReferences("src/FileOrganizer.Application/FileOrganizer.Application.csproj"));
        Assert.Equal(
            ["FileOrganizer.Application", "FileOrganizer.Domain"],
            ReadProjectReferences("src/FileOrganizer.Infrastructure/FileOrganizer.Infrastructure.csproj"));
        Assert.Equal(
            ["FileOrganizer.Application"],
            ReadProjectReferences("src/FileOrganizer.AI/FileOrganizer.AI.csproj"));
        Assert.Equal(
            ["FileOrganizer.AI", "FileOrganizer.Application", "FileOrganizer.Infrastructure"],
            ReadProjectReferences("src/FileOrganizer.Cli/FileOrganizer.Cli.csproj"));
    }

    private static string[] ReadProjectReferences(string relativeProjectPath)
    {
        string projectPath = Path.Combine(FindRepositoryRoot(), relativeProjectPath);
        return XDocument.Load(projectPath)
            .Descendants("ProjectReference")
            .Select(reference => Path.GetFileNameWithoutExtension(
                (string?)reference.Attribute("Include") ?? string.Empty))
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "FileOrganizer.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new DirectoryNotFoundException(
            "Could not locate FileOrganizer.sln from the test output directory.");
    }
}
