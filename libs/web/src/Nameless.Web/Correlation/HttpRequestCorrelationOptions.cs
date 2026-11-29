using Nameless.Configuration;

namespace Nameless.Web.Correlation;

/// <summary>
///     HTTP request correlation options.
/// </summary>
[ConfigurationSectionKey("HttpRequestCorrelation")]
public record HttpRequestCorrelationOptions {
    /// <summary>
    ///     Gets or sets the key used to store the correlation ID.
    /// </summary>
    public string HeaderKey { get; init; } = HttpRequestCorrelationDefaults.HeaderKey;

    /// <summary>
    ///     Whether it should include the correlation ID value in the response
    ///     for client side tracking.
    /// </summary>
    public bool IncludeInResponse { get; init; } = true;
}