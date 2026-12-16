using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Nameless.Configuration;
using Nameless.Helpers;
using Nameless.Lucene;

namespace Nameless.Hosting.Features.Lucene;

/// <summary>
///     Lucene Host Feature
/// </summary>
public class LuceneHostFeature : HostFeature<LuceneHostFeatureOptions> {
    /// <inheritdoc />
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        var options = ActionHelper.FromDelegate(ConfigureFeature)
                                  .WithAssemblies(context.Assemblies);

        builder.Services.RegisterConfigurationOptions<LuceneOptions, LuceneOptionsValidator>(
            builder.Configuration
        );

        // All analyzer selectors should be resolved by the same interface
        // IAnalyzerSelector, hence using TryAddEnumerable
        builder.Services.TryAddEnumerable(options.AnalyzerSelectors.Select(
            implementation => ServiceDescriptor.Singleton(
                typeof(IAnalyzerSelector),
                implementation
            )
        ));

        builder.Services.TryAddSingleton<IAnalyzerProvider, AnalyzerProvider>();
        builder.Services.TryAddSingleton<IIndexProvider, IndexProvider>();
    }
}