using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Nameless.Helpers;
using Nameless.Hosting;
using Nameless.Windows.Bootstrap;

namespace Nameless.Windows.Hosting.Features.Bootstrap;

/// <summary>
///     Bootstrapper Host Feature
/// </summary>
public class BootstrapperWinHostFeature : HostFeature<BootstrapperWinHostFeatureOptions> {
    /// <inheritdoc/>
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        var options = ActionHelper.FromDelegate(ConfigureFeature)
                                  .WithAssemblies(context.Assemblies);

        builder.Services.TryAddTransient<IBootstrapper, Bootstrapper>();
        builder.Services.TryAddEnumerable(options.Steps.Select(
            implementation => ServiceDescriptor.Transient(typeof(IStep), implementation)
        ));
    }
}
