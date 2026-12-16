using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Nameless.Configuration;
using Nameless.Helpers;
using Nameless.Workers;

namespace Nameless.Hosting.Features.Workers;

/// <summary>
///     Periodic Worker App Host Feature.
/// </summary>
public sealed class PeriodicWorkerHostFeature : HostFeature<PeriodicWorkerHostFeatureOptions> {
    /// <inheritdoc/>
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        var options = ActionHelper.FromDelegate(ConfigureFeature)
                                  .WithAssemblies(context.Assemblies);

        builder.Services.RegisterConfigurationOptions<PeriodicWorkerOptions, PeriodicWorkerOptionsValidator>(
            builder.Configuration
        );

        builder.Services.TryAddEnumerable(options.Workers.Select(
            implementation => ServiceDescriptor.Singleton(
                typeof(IHostedService),
                implementation
            )
        ));
    }
}