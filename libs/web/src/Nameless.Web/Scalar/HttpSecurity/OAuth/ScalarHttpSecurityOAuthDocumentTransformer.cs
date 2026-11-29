using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Nameless.Auth.OAuth;

namespace Nameless.Web.Scalar.HttpSecurity.OAuth;

/// <summary>
///     Scalar HTTP Security OAuth (Open API) Document Transformer
/// </summary>
public class ScalarHttpSecurityOAuthDocumentTransformer : IOpenApiDocumentTransformer {
    /// <inheritdoc />
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken) {
        var options = context.ApplicationServices.GetOptions<OAuthClientOptions>().Value;

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[ScalarHttpSecurityOAuthHelper.SecuritySchemeName] = new OpenApiSecurityScheme {
            Type = SecuritySchemeType.OAuth2,
            Flows = new OpenApiOAuthFlows {
                ClientCredentials = new OpenApiOAuthFlow {
                    TokenUrl = options.TokenEndpoint,
                    Scopes = new Dictionary<string, string>()
                }
            }
        };

        return Task.CompletedTask;
    }
}