using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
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

    // ─── PeriodicWorkerOptionsValidator ──────────────────────────────────────

    [Theory]
    [InlineData(false, "00:00:00", true)]
    [InlineData(false, "-00:00:01", true)]
    [InlineData(true, "00:00:01", true)]
    [InlineData(true, "00:00:00", false)]
    [InlineData(true, "-00:00:01", false)]
    public void Validator_ChecksIntervalOnlyWhenEnabled(bool isEnabled, string interval, bool expectedSucceeded) {
        // arrange
        var sut = new PeriodicWorkerOptionsValidator();
        var options = new PeriodicWorkerOptions { IsEnabled = isEnabled, Interval = TimeSpan.Parse(interval) };

        // act
        var result = sut.Validate(name: null, options);

        // assert
        Assert.Equal(expectedSucceeded, result.Succeeded);
    }

    // ─── Disabled worker does not call DoWorkAsync ────────────────────────────

    [Fact]
    public async Task StartAsync_WithIsEnabledFalse_DoWorkAsyncNeverCalled() {
        // arrange
        var ct = TestContext.Current.CancellationToken;
        var workCalled = false;

        var worker = new ControllablePeriodicWorker(
            CreateOptionsMonitor(nameof(ControllablePeriodicWorker), isEnabled: false),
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
    public async Task StartAsync_WithMissingConfigEntry_WorkerIsDisabledAndDoWorkAsyncNeverCalled() {
        // arrange
        var ct = TestContext.Current.CancellationToken;
        var workCalled = false;

        // only another worker is configured, so this worker's entry is missing
        // and it falls back to the default options (disabled).
        var worker = new ControllablePeriodicWorker(
            CreateOptionsMonitor("AnotherWorker", isEnabled: true),
            NullLogger<PeriodicWorker>.Instance,
            _ => {
                workCalled = true;
                return Task.CompletedTask;
            }
        );

        // act
        await worker.StartAsync(ct);

        // assert: ExecuteAsync runs in the background, so wait for it to finish
        Assert.NotNull(worker.ExecuteTask);
        await worker.ExecuteTask.WaitAsync(TimeSpan.FromSeconds(5), ct);
        Assert.True(worker.ExecuteTask.IsCompletedSuccessfully);
        Assert.False(workCalled);

        await worker.StopAsync(ct);
        worker.Dispose();
    }

    // ─── Zero interval ───────────────────────────────────────────────────────

    [Fact]
    public async Task StartAsync_WithZeroInterval_BackgroundTaskFaultsWithOptionsValidationException() {
        // arrange
        var ct = TestContext.Current.CancellationToken;
        var worker = new SimplePeriodicWorker(
            CreateOptionsMonitor(nameof(SimplePeriodicWorker), isEnabled: true, interval: "00:00:00"),
            NullLogger<PeriodicWorker>.Instance
        );

        // act
        await worker.StartAsync(ct);

        // assert: the background ExecuteTask faults with OptionsValidationException
        Assert.NotNull(worker.ExecuteTask);
        await Assert.ThrowsAsync<OptionsValidationException>(
            () => worker.ExecuteTask.WaitAsync(TimeSpan.FromSeconds(5), ct)
        );
        Assert.True(worker.ExecuteTask.IsFaulted);

        worker.Dispose();
    }

    // ─── helpers ─────────────────────────────────────────────────────────────
    private static IOptionsMonitor<PeriodicWorkerOptions> CreateOptionsMonitor(string workerName, bool isEnabled = true, string interval = "00:00:00.050") {
        var configuration = new ConfigurationBuilder()
                            .AddInMemoryCollection(new Dictionary<string, string?> {
                                [$"{PeriodicWorkerOptions.SectionKey}:{workerName}:{nameof(PeriodicWorkerOptions.IsEnabled)}"] = isEnabled.ToString(),
                                [$"{PeriodicWorkerOptions.SectionKey}:{workerName}:{nameof(PeriodicWorkerOptions.Interval)}"] = interval,
                            })
                            .Build();

        var provider = new ServiceCollection()
                       .RegisterConfigurationOptions<PeriodicWorkerOptions, PeriodicWorkerOptionsValidator>(configuration, validateOnStart: false)
                       .BuildServiceProvider();

        return provider.GetRequiredService<IOptionsMonitor<PeriodicWorkerOptions>>();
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
