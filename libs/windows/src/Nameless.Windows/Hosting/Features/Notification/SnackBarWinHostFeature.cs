using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Nameless.Hosting;
using Wpf.Ui;

namespace Nameless.Windows.Hosting.Features.Notification;

/// <summary>
///     Snack Bar Host Feature
/// </summary>
public class SnackBarWinHostFeature : HostFeature {
    /// <inheritdoc/>
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        builder.Services.TryAddSingleton<ISnackbarService, SnackbarService>();
    }
}