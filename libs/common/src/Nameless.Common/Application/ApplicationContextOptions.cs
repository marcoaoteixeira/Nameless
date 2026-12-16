using Nameless.Configuration;

namespace Nameless.Application;

/// <summary>
///     Application context options.
/// </summary>
[ConfigurationOptions(SectionKey)]
public sealed class ApplicationContextOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "ApplicationContext";

    /// <summary>
    ///     Gets or sets the name of the current environment.
    /// </summary>
    public string EnvironmentName { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the name of the application.
    /// </summary>
    public string ApplicationName { get; set; } = AppDomain.CurrentDomain.FriendlyName;

    /// <summary>
    ///     Gets or sets where the application should store its data.
    /// </summary>
    public ApplicationDataLocation ApplicationDataLocation { get; set; }

    /// <summary>
    ///     Gets or sets the version of the application.
    /// </summary>
    public string? Version { get; set; }
}