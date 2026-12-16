using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Nameless.Extensions;

[UnitTest]
public class ServiceProviderExtensionsTests {
    // --- GetLogger<T> ---

    [Fact]
    public void GetLogger_WhenLoggerFactoryRegistered_ReturnsLogger() {
        // arrange
        var services = new ServiceCollection();
        services.AddLogging();
        var provider = services.BuildServiceProvider();

        // act
        var logger = provider.GetLogger<ServiceProviderExtensionsTests>();

        // assert
        Assert.NotNull(logger);
    }

    [Fact]
    public void GetLogger_WhenNoLoggerFactory_ReturnsNullLogger() {
        // arrange
        var provider = new ServiceCollection().BuildServiceProvider();

        // act
        var logger = provider.GetLogger<ServiceProviderExtensionsTests>();

        // assert
        Assert.Same(NullLogger<ServiceProviderExtensionsTests>.Instance, logger);
    }

    [Fact]
    public void GetLogger_ByType_WhenNoLoggerFactory_ReturnsNullLogger() {
        // arrange
        var provider = new ServiceCollection().BuildServiceProvider();

        // act
        var logger = provider.GetLogger(typeof(ServiceProviderExtensionsTests));

        // assert
        Assert.Same(NullLogger.Instance, logger);
    }
}
