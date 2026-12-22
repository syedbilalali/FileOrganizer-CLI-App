namespace FileOrganizer.Domain.Files;

/// <summary>
/// The normalized extension and category assigned from a file name only.
/// </summary>
/// <param name="Extension">The lower-case extension, including its leading dot, or an empty string when none exists.</param>
/// <param name="Category">The broad category assigned to the extension.</param>
public sealed record FileTypeClassification(string Extension, FileCategory Category);
