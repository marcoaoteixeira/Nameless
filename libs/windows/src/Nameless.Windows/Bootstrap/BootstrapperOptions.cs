using Nameless.Configuration;

namespace Nameless.Windows.Bootstrap;

/// <summary>
///     The Bootstrap warmup options.
/// </summary>
[ConfigurationSectionKey("Bootstrapper")]
public record BootstrapperOptions {
    /// <summary>
    ///     Gets or sets the timeout.
    /// </summary>
    public TimeSpan? Timeout { get; init; }
}