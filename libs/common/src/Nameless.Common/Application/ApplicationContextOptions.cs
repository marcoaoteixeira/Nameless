using Nameless.Configuration;

namespace Nameless.Application;

/// <summary>
///     Application context options.
/// </summary>
[ConfigurationSectionKey(SectionKey)]
public record ApplicationContextOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "ApplicationContext";

    /// <summary>
    ///     Gets or sets the name of the current environment.
    /// </summary>
    public string EnvironmentName { get; init; } = string.Empty;

    /// <summary>
    ///     Gets or sets the name of the application.
    /// </summary>
    public string ApplicationName { get; init; } = AppDomain.CurrentDomain.FriendlyName;

    /// <summary>
    ///     Gets or sets where the application should store its data.
    /// </summary>
    public ApplicationDataLocation ApplicationDataLocation { get; init; }

    /// <summary>
    ///     Gets or sets the version of the application.
    /// </summary>
    public string? Version { get; init; }
}