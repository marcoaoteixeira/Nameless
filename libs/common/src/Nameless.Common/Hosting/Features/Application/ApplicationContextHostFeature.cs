using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Nameless.Application;
using Nameless.Configuration;

namespace Nameless.Hosting.Features.Application;

/// <summary>
///     Application Context Host Feature
/// </summary>
public class ApplicationContextHostFeature : HostFeature {
    /// <inheritdoc/>
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        builder.Services.RegisterConfigurationOptions<ApplicationContextOptions, ApplicationContextOptionsValidator>(
            builder.Configuration
        );

        builder.Services.TryAddSingleton<IApplicationContext, ApplicationContext>();
    }
}