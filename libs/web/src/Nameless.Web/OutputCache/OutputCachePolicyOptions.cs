using Nameless.Configuration;

namespace Nameless.Web.OutputCache;

/// <summary>
///     Represents a policy that defines how long a cache is allowed
///     live.
/// </summary>
[ConfigurationSectionKey(SectionKey, UseChildren = true)]
public record OutputCachePolicyOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "OutputCachePolicies";

    /// <summary>
    ///     Gets or sets the duration.
    /// </summary>
    public TimeSpan Duration { get; init; }

    /// <summary>
    ///     Whether it should skip this policy.
    /// </summary>
    public bool Skip { get; init; }
}