using Microsoft.Extensions.Options;
using Nameless.Application;
using Nameless.Contracts;
using Nameless.WinApp.Infrastructure.Options;
using Nameless.Windows.Bootstrap;
using Nameless.Windows.Bootstrap.Notification;
using Nameless.Windows.UI;
using System.Windows;

namespace Nameless.WinApp.Views.Windows;

public interface ISplashScreenWindow : IWindow;

public partial class SplashScreenWindow : ISplashScreenWindow {
    private readonly IApplicationContext _applicationContext;
    private readonly IBootstrapper _bootstrapper;
    private readonly SplashScreenOptions _options;
    private readonly IProgress<StepProgress> _progress;

    public SplashScreenWindow(IApplicationContext applicationContext, IBootstrapper bootstrapper, IOptions<SplashScreenOptions> options) {
        _applicationContext = Throws.When.Null(applicationContext);
        _bootstrapper = Throws.When.Null(bootstrapper);
        _options = Throws.When.Null(options).Value;
        _progress = new Progress<StepProgress>(StepProgressReporter);

        InitializeComponent();
        Initialize();
    }

    private void Initialize() {
        ApplicationVersionTextBlock.Text = _applicationContext.Version;
    }

    public void Show(WindowStartupLocation startupLocation) {
        WindowStartupLocation = startupLocation;

        ShowDialog();
    }

    // ReSharper disable once AsyncVoidEventHandlerMethod
    private async void SplashScreenReady(object? sender, EventArgs e) {
        using var cts = new CancellationTokenSource(_options.Timeout);

        await _bootstrapper.RunAsync(_progress, cts.Token)
                           .ContinueWith(_ => Dispatcher.Invoke(Close), cts.Token)
                           .SkipContextSync();
    }

    private void StepProgressReporter(StepProgress report) {
        Dispatcher.Invoke(() => {
            StepNameTextBlock.Text = string.Empty;
            StepMessageTextBlock.Text = report.Message;
        });
    }
}