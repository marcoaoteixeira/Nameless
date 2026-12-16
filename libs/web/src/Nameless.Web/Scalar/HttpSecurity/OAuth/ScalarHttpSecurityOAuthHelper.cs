using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nameless.Auth.OAuth;
using Scalar.AspNetCore;

namespace Nameless.Web.Scalar.HttpSecurity.OAuth;

/// <summary>
///     Scalar HTTP Security OAuth Helper
/// </summary>
public static class ScalarHttpSecurityOAuthHelper {
    /// <summary>
    ///     Configures Scalar to use OAuth security scheme (client credentials).
    /// </summary>
    /// <param name="opts">
    ///     The Scalar options
    /// </param>
    /// <param name="ctx">
    ///     The HTTP context
    /// </param>
    public static void Configure(ScalarOptions opts, HttpContext ctx) {
        const string SecuritySchemeName = "OAuth";

        var options = ctx.RequestServices.GetRequiredService<IOptions<OAuthClientOptions>>().Value;

        // Browser token calls go through the local proxy to avoid the identity server's
        // missing CORS headers.
        opts.WithProxy($"{ctx.Request.Scheme}://{ctx.Request.Host}{WebApplicationExtensions.ScalarRoute}")
            .AddPreferredSecuritySchemes(SecuritySchemeName)
            .AddOAuth2Flows(SecuritySchemeName, flow => {
                flow.ClientCredentials = new ClientCredentialsFlow {
                    ClientId = options.ClientId,
                    ClientSecret = options.ClientSecret,
                    TokenUrl = options.TokenEndpoint.ToString(),
                };
            });
    }
}
