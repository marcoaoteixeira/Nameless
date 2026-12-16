using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Nameless.Configuration;
using Nameless.Hosting;
using Nameless.Web.Localization;

namespace Nameless.Web.Hosting.Features.Localization;

/// <summary>
///     Registers <see cref="IStringLocalizer"/> backed by per-culture JSON
///     files and uses the request localization middleware.
/// </summary>
/// <remarks>
///     <para>
///         Opt-in: add it after the routing feature, for example
///         <c>features.AddAfter&lt;RoutingWebHostFeature&gt;(new JsonLocalizationWebHostFeature())</c>.
///     </para>
///     <para>
///         The localization files are read from the <see cref="IFileProvider"/>
///         registered with the <see cref="FileProviderServiceKey"/> key, which
///         defaults to the content root. Replace it with
///         <c>AddKeyedSingleton</c> (not <c>TryAddKeyedSingleton</c>).
///     </para>
/// </remarks>
public class JsonLocalizationWebHostFeature : HostFeature, IWebHostFeature {
    /// <summary>
    ///     The service key of the <see cref="IFileProvider"/> that provides the
    ///     localization files.
    /// </summary>
    public const string FileProviderServiceKey = "Nameless.Web.Localization.FileProvider";

    /// <inheritdoc />
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        builder.Services.RegisterConfigurationOptions<JsonLocalizationOptions, JsonLocalizationOptionsValidator>(
            builder.Configuration
        );

        builder.Services.TryAddKeyedSingleton(
            serviceKey: FileProviderServiceKey,
            instance: builder.Environment.ContentRootFileProvider
        );
        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.TryAddSingleton<JsonLocalizationStore>();
        builder.Services.TryAddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
        builder.Services.TryAdd(ServiceDescriptor.Singleton(typeof(IStringLocalizer<>), typeof(StringLocalizer<>)));
        builder.Services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IConfigureOptions<RequestLocalizationOptions>, RequestLocalizationOptionsSetup>()
        );
    }

    /// <inheritdoc />
    public void Use(WebApplication app, HostFeatureContext context) {
        // Loads the localization files now, so invalid files stop the
        // application before it serves any request.
        _ = app.Services.GetRequiredService<JsonLocalizationStore>();

        app.UseRequestLocalization();
    }
}
