using Nameless.Configuration;

namespace Nameless.Web.Localization;

/// <summary>
///     Options for the JSON-file-backed localization.
/// </summary>
[ConfigurationOptions(SectionKey)]
public sealed class JsonLocalizationOptions {
    /// <summary>
    ///     The configuration section key for this option.
    /// </summary>
    public const string SectionKey = "JsonLocalization";

    /// <summary>
    ///     Gets or sets the path of the directory that contains the
    ///     localization files, relative to the root of the file provider.
    /// </summary>
    public string FileDirectoryRelativePath { get; set; } = "loc";

    /// <summary>
    ///     Gets or sets whether the localization files must be reloaded
    ///     when they change.
    /// </summary>
    public bool AutoReload { get; set; } = true;

    /// <summary>
    ///     Gets or sets the default culture name. It is the default request
    ///     culture and the last link of the lookup fallback chain, so a
    ///     localization file for it must exist.
    /// </summary>
    public string DefaultCulture { get; set; } = "en-US";
}
