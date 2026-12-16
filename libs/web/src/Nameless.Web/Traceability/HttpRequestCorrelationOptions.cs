using Nameless.Configuration;

namespace Nameless.Web.Traceability;

/// <summary>
///     HTTP request correlation options.
/// </summary>
[ConfigurationOptions(SectionKey)]
public sealed record HttpRequestCorrelationOptions {
    internal static readonly string DefaultHeaderKey = "X-Correlation-ID";

    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "Traceability:HttpRequestCorrelation";

    /// <summary>
    ///     Gets or sets the key used to store the correlation ID.
    /// </summary>
    public string HeaderKey { get; init; } = DefaultHeaderKey;

    /// <summary>
    ///     Whether it should include the correlation ID value in the response
    ///     for client side tracking.
    /// </summary>
    public bool IncludeInResponse { get; init; } = true;
}