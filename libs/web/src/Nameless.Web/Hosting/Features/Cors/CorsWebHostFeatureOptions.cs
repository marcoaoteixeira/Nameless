namespace Nameless.Web.Hosting.Features.Cors;

/// <summary>
///     CORS feature options.
/// </summary>
public class CorsWebHostFeatureOptions {
    /// <summary>
    ///     Whether it should include builtin policies.
    /// </summary>
    public bool IncludeBuiltinPolicies { get; set; }
}
