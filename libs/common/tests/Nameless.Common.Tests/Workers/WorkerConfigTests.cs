using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Nameless.Configuration;

namespace Nameless.Workers;

[IntegrationTest]
public class WorkerConfigTests {
    // ─── IsDisabled ──────────────────────────────────────────────────────────

    [Fact]
    public void IsDisabled_WhenIsEnabledFalse_ReturnsTrue() {
        // arrange
        var options = new PeriodicWorkerOptions { IsEnabled = false, Interval = TimeSpan.FromMilliseconds(50) };

        // act & assert
        Assert.True(options.IsDisabled);
    }

    [Fact]
    public void IsDisabled_WhenIsEnabledTrue_ReturnsFalse() {
        // arrange
        var options = new PeriodicWorkerOptions { IsEnabled = true, Interval = TimeSpan.FromMilliseconds(50) };

        // act & assert
        Assert.False(options.IsDisabled);
    }

    // ─── Disabled worker does not call DoWorkAsync ────────────────────────────

    [Fact]
    public async Task StartAsync_WithIsEnabledFalse_DoWorkAsyncNeverCalled() {
        // arrange
        var ct = TestContext.Current.CancellationToken;
        var workCalled = false;

        var worker = new ControllablePeriodicWorker(
            CreateOptionsMonitor(isEnabled: false),
            NullLogger<PeriodicWorker>.Instance,
            _ => {
                workCalled = true;
                return Task.CompletedTask;
            }
        );

        // act
        await worker.StartAsync(ct);
        await Task.Delay(200, ct);

        // assert
        Assert.False(workCalled);

        await worker.StopAsync(ct);
        worker.Dispose();
    }

    // ─── Missing configuration entry ─────────────────────────────────────────

    [Fact]
    public async Task StartAsync_WithMissingConfigEntry_BackgroundTaskFaultsWithMissingConfigurationException() {
        // arrange
        var ct = TestContext.Current.CancellationToken;
        var monitor = CreateOptionsMonitor();

        var worker = new SimplePeriodicWorker(
            monitor,
            NullLogger<PeriodicWorker>.Instance
        );

        // act
        await worker.StartAsync(ct);

        // give background task time to fault
        await Task.Delay(200, ct);

        // assert: the background ExecuteTask is faulted with MissingConfigurationException
        Assert.NotNull(worker.ExecuteTask);
        Assert.True(worker.ExecuteTask.IsFaulted);
        Assert.IsType<MissingConfigurationException>(
            worker.ExecuteTask.Exception!.InnerExceptions[0]
        );

        worker.Dispose();
    }

    // ─── Zero interval ───────────────────────────────────────────────────────

    [Fact]
    public async Task StartAsync_WithZeroInterval_BackgroundTaskFaultsWithInvalidOperationException() {
        // arrange
        var ct = TestContext.Current.CancellationToken;
        var worker = new SimplePeriodicWorker(
            CreateOptionsMonitor(isEnabled: true, interval: "00:00:00"),
            NullLogger<PeriodicWorker>.Instance
        );

        // act
        await worker.StartAsync(ct);

        // give background task time to fault
        await Task.Delay(200, ct);

        // assert: the background ExecuteTask is faulted with InvalidOperationException
        Assert.NotNull(worker.ExecuteTask);
        Assert.True(worker.ExecuteTask.IsFaulted);
        Assert.IsType<InvalidOperationException>(
            worker.ExecuteTask.Exception!.InnerExceptions[0]
        );

        worker.Dispose();
    }

    // ─── helpers ─────────────────────────────────────────────────────────────
    private static IOptionsMonitor<PeriodicWorkerOptions> CreateOptionsMonitor(bool isEnabled = true, string interval = "00:00:00.050")
    {
        var mocker = new Mock<IOptionsMonitor<PeriodicWorkerOptions>>();

        mocker.Setup(mock => mock.Get(It.IsAny<string>()))
              .Returns(new PeriodicWorkerOptions {
                  IsEnabled = isEnabled,
                  Interval = TimeSpan.Parse(interval)
              });

        return mocker.Object;
    }
    
    // ─── test doubles ─────────────────────────────────────────────────────────

    public sealed class SimplePeriodicWorker(IOptionsMonitor<PeriodicWorkerOptions> monitor, ILogger<PeriodicWorker> logger) : PeriodicWorker(monitor, logger) {
        public override string Name => nameof(SimplePeriodicWorker);
        public override Task DoWorkAsync(CancellationToken ct) {
            return Task.Delay(Timeout.Infinite, ct);
        }
    }

    public sealed class ControllablePeriodicWorker(IOptionsMonitor<PeriodicWorkerOptions> monitor, ILogger<PeriodicWorker> logger, Func<CancellationToken, Task> work) : PeriodicWorker(monitor, logger) {
        public override string Name => nameof(ControllablePeriodicWorker);
        public override Task DoWorkAsync(CancellationToken ct) {
            return work(ct);
        }
    }
}
