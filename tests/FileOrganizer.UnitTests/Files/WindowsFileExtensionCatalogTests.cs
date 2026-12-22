using FileOrganizer.Domain.Files;
using Xunit;

namespace FileOrganizer.UnitTests.Files;

public sealed class WindowsFileExtensionCatalogTests
{
    [Theory]
    [InlineData("report.pdf", FileCategory.DocumentsAndEbooks)]
    [InlineData("photo.webp", FileCategory.Images)]
    [InlineData("track.flac", FileCategory.Audio)]
    [InlineData("clip.mkv", FileCategory.Video)]
    [InlineData("archive.7z", FileCategory.ArchivesAndBundles)]
    [InlineData("installer.msi", FileCategory.ExecutablesAndInstallers)]
    [InlineData("program.cs", FileCategory.ScriptsAndSourceCode)]
    [InlineData("records.sqlite", FileCategory.DataAndStructuredText)]
    [InlineData("page.html", FileCategory.Web)]
    [InlineData("message.eml", FileCategory.EmailAndCalendar)]
    [InlineData("typeface.woff2", FileCategory.Fonts)]
    [InlineData("model.stl", FileCategory.DesignCadAnd3D)]
    [InlineData("machine.vhdx", FileCategory.DiskImagesAndVirtualMachines)]
    [InlineData("snapshot.bak", FileCategory.BackupAndSynchronization)]
    [InlineData("driver.sys", FileCategory.WindowsSystemAndConfiguration)]
    [InlineData("shortcut.lnk", FileCategory.ShortcutsAndLinks)]
    public void ClassifyFileNameMapsRepresentativeExtensionsToEverySupportedCategory(
        string fileName,
        FileCategory expectedCategory)
    {
        FileTypeClassification result = WindowsFileExtensionCatalog.ClassifyFileName(fileName);

        Assert.Equal(expectedCategory, result.Category);
    }

    [Theory]
    [InlineData("PDF", ".pdf", FileCategory.DocumentsAndEbooks)]
    [InlineData(".JpG", ".jpg", FileCategory.Images)]
    [InlineData(" .TAR.GZ ", ".tar.gz", FileCategory.ArchivesAndBundles)]
    public void ClassifyExtensionNormalizesDotsWhitespaceAndCase(
        string extension,
        string expectedExtension,
        FileCategory expectedCategory)
    {
        FileTypeClassification result = WindowsFileExtensionCatalog.ClassifyExtension(extension);

        Assert.Equal(expectedExtension, result.Extension);
        Assert.Equal(expectedCategory, result.Category);
    }

    [Fact]
    public void ClassifyFileNamePrefersCompoundExtensionsAndUsesFinalSuffixOtherwise()
    {
        FileTypeClassification archive = WindowsFileExtensionCatalog.ClassifyFileName("backup.final.TAR.GZ");
        FileTypeClassification source = WindowsFileExtensionCatalog.ClassifyFileName("release.notes.CS");

        Assert.Equal(".tar.gz", archive.Extension);
        Assert.Equal(FileCategory.ArchivesAndBundles, archive.Category);
        Assert.Equal(".cs", source.Extension);
        Assert.Equal(FileCategory.ScriptsAndSourceCode, source.Category);
    }

    [Theory]
    [InlineData("README", "")]
    [InlineData(".gitignore", "")]
    [InlineData("folder\\.editorconfig", "")]
    [InlineData("trailing-dot.", "")]
    public void ClassifyFileNameTreatsExtensionlessNamesAndSingleDotfilesAsOther(
        string fileName,
        string expectedExtension)
    {
        FileTypeClassification result = WindowsFileExtensionCatalog.ClassifyFileName(fileName);

        Assert.Equal(expectedExtension, result.Extension);
        Assert.Equal(FileCategory.Other, result.Category);
    }

    [Fact]
    public void UnknownExtensionIsNormalizedAndPreserved()
    {
        FileTypeClassification result = WindowsFileExtensionCatalog.ClassifyFileName("custom.vendorFormat");

        Assert.Equal(".vendorformat", result.Extension);
        Assert.Equal(FileCategory.Other, result.Category);
    }

    [Theory]
    [InlineData("source.m", FileCategory.ScriptsAndSourceCode)]
    [InlineData("source.ts", FileCategory.ScriptsAndSourceCode)]
    [InlineData("clip.mts", FileCategory.Video)]
    [InlineData("machine.vhd", FileCategory.DiskImagesAndVirtualMachines)]
    [InlineData("driver.inx", FileCategory.WindowsSystemAndConfiguration)]
    [InlineData("trace.log", FileCategory.DataAndStructuredText)]
    [InlineData("library.dll", FileCategory.WindowsSystemAndConfiguration)]
    [InlineData("comic.cbz", FileCategory.DocumentsAndEbooks)]
    [InlineData("vector.svg", FileCategory.Images)]
    [InlineData("opaque.bin", FileCategory.Other)]
    [InlineData("link.url", FileCategory.ShortcutsAndLinks)]
    public void ClassifyFileNameUsesDocumentedAmbiguousExtensionMappings(
        string fileName,
        FileCategory expectedCategory)
    {
        Assert.Equal(expectedCategory, WindowsFileExtensionCatalog.ClassifyFileName(fileName).Category);
    }
}
