using Nameless.Configuration;

namespace Nameless.Web.HealthCheck;

/// <summary>
///     Health check configuration options.
/// </summary>
[ConfigurationSectionKey(SectionKey)]
public record HealthCheckOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "HealthCheck";

    /// <summary>
    ///     Gets or sets the liveness route path. Default is <c>health</c>.
    /// </summary>
    public string LivenessPath { get; init; } = "health";

    /// <summary>
    ///     Gets or sets the readiness route path. Default is <c>ready</c>.
    /// </summary>
    public string ReadinessPath { get; init; } = "ready";

    /// <summary>
    ///     Gets or sets the readiness tags.
    /// </summary>
    public string[] ReadinessTags { get; init; } = [];
}