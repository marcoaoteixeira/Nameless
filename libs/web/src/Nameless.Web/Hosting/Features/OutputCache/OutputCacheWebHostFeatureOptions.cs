namespace Nameless.Web.Hosting.Features.OutputCache;

/// <summary>
///     Output Cache Feature Options.
/// </summary>
public sealed class OutputCacheWebHostFeatureOptions {
    /// <summary>
    ///     Whether it should add the default policies.
    /// </summary>
    public bool IncludeDefaultPolicies { get; private set; }

    /// <summary>
    ///     Defines whether it should include the default policies when registering.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current <see cref="OutputCacheWebHostFeatureOptions"/> instace
    ///     so other actions can be chained.
    /// </returns>
    public OutputCacheWebHostFeatureOptions WithIncludeDefaultPolicies(bool value) {
        IncludeDefaultPolicies = value;

        return this;
    }
}