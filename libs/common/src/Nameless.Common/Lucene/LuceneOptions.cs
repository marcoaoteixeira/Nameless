using Nameless.Configuration;

namespace Nameless.Lucene;

/// <summary>
///     Lucene Options
/// </summary>
[ConfigurationSectionKey(SectionKey)]
public record LuceneOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "Lucene";

    /// <summary>
    ///     Gets or initializes the directory name used to store the Lucene index files.
    /// </summary>
    public string DirectoryRelativePath { get; init; } = "lucene";
}