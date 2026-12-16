using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Nameless.Configuration;
using Nameless.Hosting;
using Nameless.Web.Traceability;

namespace Nameless.Web.Hosting.Features.Traceability;

/// <summary>
///     Registers the HTTP request correlation ID services and uses their middleware.
/// </summary>
public class TraceabilityWebHostFeature : HostFeature, IWebHostFeature {
    /// <inheritdoc />
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        builder.Services.RegisterConfigurationOptions<HttpRequestCorrelationOptions, HttpRequestCorrelationOptionsValidator>(
            builder.Configuration
        );
    }

    /// <inheritdoc />
    public void Use(WebApplication app, HostFeatureContext context) {
        app.UseMiddleware<HttpRequestCorrelationMiddleware>(
            app.Services.GetRequiredService<IOptions<HttpRequestCorrelationOptions>>()
        );
    }
}
