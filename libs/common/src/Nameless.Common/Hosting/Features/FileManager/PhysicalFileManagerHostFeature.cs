using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Nameless.Helpers;
using Nameless.IO.FileManager;
using Nameless.IO.FileManager.Physical;

namespace Nameless.Hosting.Features.FileManager;

/// <summary>
///     Physical File Manager Host Feature
/// </summary>
public class PhysicalFileManagerHostFeature : HostFeature<PhysicalFileManagerHostFeatureOptions> {
    /// <inheritdoc />
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        var options = ActionHelper.FromDelegate(ConfigureFeature);

        if (options.Roots.Count == 0) {
            builder.Services.TryAddSingleton<IFileManager>(
                new PhysicalFileManager(AppContext.BaseDirectory)
            );

            return;
        }

        if (options.Roots.TryGetValue(string.Empty, out var output)) {
            builder.Services.TryAddSingleton<IFileManager>(
                instance: new PhysicalFileManager(output)
            );
        }

        foreach (var root in options.Roots) {
            if (string.IsNullOrWhiteSpace(root.Key)) { continue; }

            builder.Services.TryAddKeyedSingleton<IFileManager>(
                serviceKey: root.Key,
                instance: new PhysicalFileManager(root.Value)
            );
        }
    }
}