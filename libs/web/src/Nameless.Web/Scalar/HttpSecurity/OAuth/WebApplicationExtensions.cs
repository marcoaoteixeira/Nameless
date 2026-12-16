using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nameless.Auth.OAuth;
using System.Net.Http.Headers;

namespace Nameless.Web.Scalar.HttpSecurity.OAuth;

/// <summary>
///     Same-origin proxy for Scalar OAuth2 token requests. Scalar's "Authorize"
///     runs in the browser, so the identity server must allow CORS for the
///     sample origin; it does not. Scalar sends the request to
///     <c>{ProxyUrl}?scalar_url={target}</c> and this endpoint forwards it
///     server-side. Only the configured token endpoint is allowed.
/// </summary>
public static class WebApplicationExtensions {
    /// <summary>
    ///     Gets the route for Scalar (proxy)
    /// </summary>
    public const string ScalarRoute = "/scalar-proxy";

    extension(WebApplication app) {
        /// <summary>
        ///     Maps Scalar (proxy) endpoint for OAuth token requests.
        /// </summary>
        public void MapScalarOAuthProxy() {
            var options = app.Services.GetRequiredService<IOptions<OAuthClientOptions>>().Value;

            app.MapPost(ScalarRoute, async (HttpContext httpContext, IHttpClientFactory httpClientFactory, CancellationToken cancellationToken) => {
                var target = httpContext.Request.Query["scalar_url"].ToString();
                if (!string.Equals(target, options.TokenEndpoint.ToString(), StringComparison.OrdinalIgnoreCase)) {
                    return Results.BadRequest("Target not allowed.");
                }

                using var content = new StreamContent(httpContext.Request.Body);
                if (MediaTypeHeaderValue.TryParse(httpContext.Request.ContentType, out var contentType)) {
                    content.Headers.ContentType = contentType;
                }

                using var request = new HttpRequestMessage(HttpMethod.Post, target);

                request.Content = content;

                if (httpContext.Request.Headers.Authorization.Count > 0) {
                    request.Headers.TryAddWithoutValidation(
                        name: "Authorization",
                        value: httpContext.Request.Headers.Authorization.ToString()
                    );
                }

                using var response = await httpClientFactory.CreateClient()
                                                            .SendAsync(request, cancellationToken);

                var body = await response.Content.ReadAsStringAsync(cancellationToken);

                return Results.Text(
                    body,
                    response.Content.Headers.ContentType?.ToString() ?? ContentTypes.Json,
                    statusCode: (int)response.StatusCode
                );
            }).WithDisplayName("Scalar OAuth Proxy")
              .WithDescription("""
                               Proxies OAuth token requests from Scalar to the configured token endpoint.
                               The target URL must match the configured endpoint; requests to any other
                               target are rejected. The request body, content type, and Authorization
                               header are forwarded to the token endpoint, and its response body, content
                               type, and HTTP status code are returned to Scalar.
                               """)
              .AllowAnonymous()
              .ExcludeFromDescription();
        }
    }
}
