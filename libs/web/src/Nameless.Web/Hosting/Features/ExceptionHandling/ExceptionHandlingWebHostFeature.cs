using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Nameless.Helpers;
using Nameless.Hosting;

namespace Nameless.Web.Hosting.Features.ExceptionHandling;

/// <summary>
///     Registers the error handling services and uses the exception handler middleware.
/// </summary>
public class ExceptionHandlingWebHostFeature : HostFeature<ExceptionHandlingWebHostFeatureOptions>, IWebHostFeature {
    private readonly Lazy<ExceptionHandlingWebHostFeatureOptions> _opts;

    internal ExceptionHandlingWebHostFeatureOptions Opts => _opts.Value;

    /// <summary>
    ///     Initializes a new instance of
    ///     <see cref="ExceptionHandlingWebHostFeature"/> class.
    /// </summary>
    public ExceptionHandlingWebHostFeature() {
        _opts = new Lazy<ExceptionHandlingWebHostFeatureOptions>(GetOpts);
    }

    /// <inheritdoc />
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        builder.Services.TryAdd(Opts.ExceptionHandlers.Select(
            implementation => ServiceDescriptor.Singleton(
                typeof(IExceptionHandler),
                implementation
            )
        ));
    }

    /// <inheritdoc />
    public void Use(WebApplication app, HostFeatureContext context) {
        app.UseExceptionHandler(
            ActionHelper.FromDelegate(Opts.ConfigureExceptionHandlerOptions)
        );
    }

    private ExceptionHandlingWebHostFeatureOptions GetOpts() {
        return ActionHelper.FromDelegate(ConfigureFeature);
    }
}
