using Microsoft.AspNetCore.Http;
using Nameless.Configuration;

namespace Nameless.Web.RequestTimeout;

/// <summary>
///     Request Timeout Policy.
/// </summary>
[ConfigurationSectionKey(SectionKey, UseChildren = true)]
public record RequestTimeoutPolicyOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "RequestTimeoutPolicies";

    /// <summary>
    ///     Gets the timeout to apply to the policy.
    /// </summary>
    public TimeSpan ExpiresIn { get; init; }
    
    /// <summary>
    ///     Gets the response HTTP status code.
    ///     Default is <see cref="StatusCodes.Status408RequestTimeout"/>.
    /// </summary>
    public int HttpStatusCode { get; init; } = StatusCodes.Status408RequestTimeout;

    /// <summary>
    ///     Whether it should apply the policy.
    /// </summary>
    public bool Skip { get; init; }
}