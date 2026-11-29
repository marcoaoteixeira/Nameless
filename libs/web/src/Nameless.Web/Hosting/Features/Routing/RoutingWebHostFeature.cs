using Microsoft.AspNetCore.Builder;
using Nameless.Hosting;

namespace Nameless.Web.Hosting.Features.Routing;

/// <summary>
///     Uses the endpoint routing middleware.
/// </summary>
public class RoutingWebHostFeature : HostFeature, IWebHostFeature {
    /// <inheritdoc />
    public void Use(WebApplication app, HostFeatureContext context) {
        app.UseRouting();
    }
}
