using Nameless.Configuration;

namespace Nameless.Web.Traceability;

/// <summary>
///     HTTP request correlation options.
/// </summary>
[ConfigurationSectionKey(SectionKey)]
public record HttpRequestCorrelationOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "Traceability:HttpRequestCorrelation";

    /// <summary>
    ///     Gets or sets the key used to store the correlation ID.
    /// </summary>
    public string HeaderKey { get; init; } = TraceabilityDefaults.HttpRequestCorrelation.HeaderKey;

    /// <summary>
    ///     Whether it should include the correlation ID value in the response
    ///     for client side tracking.
    /// </summary>
    public bool IncludeInResponse { get; init; } = true;
}