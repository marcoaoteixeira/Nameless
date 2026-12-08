using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Nameless.Hosting;
using Nameless.Web.Traceability;

namespace Nameless.Web.Hosting.Features.Traceability;

/// <summary>
///     Registers the HTTP request correlation ID services and uses their middleware.
/// </summary>
public class TraceabilityWebHostFeature : HostFeature, IWebHostFeature {
    /// <inheritdoc />
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        builder.Services.ConfigureOptionsFor<HttpRequestCorrelationOptions, HttpRequestCorrelationOptionsValidator>(
            builder.Configuration
        );
    }

    /// <inheritdoc />
    public void Use(WebApplication app, HostFeatureContext context) {
        app.UseMiddleware<HttpRequestCorrelationMiddleware>(
            app.Services.GetOptions<HttpRequestCorrelationOptions>()
        );
    }
}
