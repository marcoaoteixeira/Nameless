using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Nameless.Hosting.Features.FileManager;
using Nameless.IO.FileManager;
using Nameless.Testing.Tools.Mockers.Hosting;

namespace Nameless.Hosting.Features;

[UnitTest]
public class PhysicalFileManagerHostFeatureTests {
    [Fact]
    public void Register_WhenRootsIsEmpty_ThenResolveAppContextBaseDirectoryRoot() {
        // assert
        var hostApplicationBuilder = new HostApplicationBuilderMocker().WithServices(new ServiceCollection()).Build();
        var sut = new PhysicalFileManagerHostFeature();
        var root = AppContext.BaseDirectory;

        // act
        sut.Register(hostApplicationBuilder, new HostFeatureContext([], NullLogger.Instance));
        using var provider = hostApplicationBuilder.Services.BuildServiceProvider();
        var fileManager = provider.GetService<IFileManager>();

        // assert
        Assert.Multiple(
            () => Assert.NotNull(fileManager),
            () => Assert.Equal(root, string.Concat(fileManager!.Root, SysPath.DirectorySeparatorChar))
        );
    }

    [Fact]
    public void Register_WhenConfigureRoot_ThenResolveSpecifiedRoot() {
        // assert
        var hostApplicationBuilder = new HostApplicationBuilderMocker().WithServices(new ServiceCollection()).Build();
        var sut = new PhysicalFileManagerHostFeature();
        var root = SysPath.GetTempPath();

        // act
        sut.Configure(opts => opts.WithRoot(root));
        sut.Register(hostApplicationBuilder, new HostFeatureContext([], NullLogger.Instance));

        using var provider = hostApplicationBuilder.Services.BuildServiceProvider();
        var fileManager = provider.GetService<IFileManager>();

        // assert
        Assert.Multiple(
            () => Assert.NotNull(fileManager),
            () => Assert.Equal(root, string.Concat(fileManager!.Root, SysPath.DirectorySeparatorChar))
        );
    }

    [Fact]
    public void Register_WhenConfigureSpecificRoot_ThenResolveSpecificRoot() {
        // assert
        var hostApplicationBuilder = new HostApplicationBuilderMocker().WithServices(new ServiceCollection()).Build();
        var sut = new PhysicalFileManagerHostFeature();
        const string Key = "my_root";
        var root = SysPath.Combine(SysPath.GetTempPath(), $"{Guid.CreateVersion7():N}{SysPath.DirectorySeparatorChar}");

        // act
        sut.Configure(opts => opts.WithRootFor(Key, root));
        sut.Register(hostApplicationBuilder, new HostFeatureContext([], NullLogger.Instance));

        using var provider = hostApplicationBuilder.Services.BuildServiceProvider();
        var fileManager = provider.GetKeyedService<IFileManager>(Key);

        // assert
        Assert.Multiple(
            () => Assert.NotNull(fileManager),
            () => Assert.Equal(root, string.Concat(fileManager!.Root, SysPath.DirectorySeparatorChar))
        );
    }

    [Fact]
    public void Register_WhenConfigureMoreThanOneSpecificRoot_ThenResolveSpecificRootByKey() {
        // assert
        var hostApplicationBuilder = new HostApplicationBuilderMocker().WithServices(new ServiceCollection()).Build();
        var sut = new PhysicalFileManagerHostFeature();
        const string KeyA = "my_root_a";
        const string KeyB = "my_root_b";
        var rootA = SysPath.Combine(SysPath.GetTempPath(), $"{Guid.CreateVersion7():N}{SysPath.DirectorySeparatorChar}");
        var rootB = SysPath.Combine(SysPath.GetTempPath(), $"{Guid.CreateVersion7():N}{SysPath.DirectorySeparatorChar}");

        // act
        sut.Configure(opts => opts.WithRootFor(KeyA, rootA).WithRootFor(KeyB, rootB));
        sut.Register(hostApplicationBuilder, new HostFeatureContext([], NullLogger.Instance));

        using var provider = hostApplicationBuilder.Services.BuildServiceProvider();
        var fileManagerA = provider.GetKeyedService<IFileManager>(KeyA);
        var fileManagerB = provider.GetKeyedService<IFileManager>(KeyB);

        // assert
        Assert.Multiple(
            () => Assert.NotNull(fileManagerA),
            () => Assert.NotNull(fileManagerB),
            () => Assert.Equal(rootA, string.Concat(fileManagerA!.Root, SysPath.DirectorySeparatorChar)),
            () => Assert.Equal(rootB, string.Concat(fileManagerB!.Root, SysPath.DirectorySeparatorChar))
        );
    }

    [Fact]
    public void Register_WhenDuplicateRootName_ThenLastRootWins() {
        // arrange
        var hostApplicationBuilder = new HostApplicationBuilderMocker().WithServices(new ServiceCollection()).Build();
        var sut = new PhysicalFileManagerHostFeature();
        const string Key = "key";
        var root = SysPath.GetTempPath();

        // act
        sut.Configure(opts => opts.WithRootFor(Key, AppContext.BaseDirectory)
                                  .WithRootFor(Key, root));
        sut.Register(hostApplicationBuilder, new HostFeatureContext([], NullLogger.Instance));

        using var provider = hostApplicationBuilder.Services.BuildServiceProvider();
        var fileManager = provider.GetKeyedService<IFileManager>(Key);

        // assert
        Assert.Multiple(
            () => Assert.NotNull(fileManager),
            () => Assert.Equal(root, string.Concat(fileManager!.Root, SysPath.DirectorySeparatorChar))
        );
    }

    [Fact]
    public void Register_WhenConfigureDefaultRoot_WhenConfigureMoreThanOneSpecificRoot_ThenResolveSpecificRootByKeyAndDefaultRootWithoutKey() {
        // assert
        var hostApplicationBuilder = new HostApplicationBuilderMocker().WithServices(new ServiceCollection()).Build();
        var sut = new PhysicalFileManagerHostFeature();
        const string KeyA = "my_root_a";
        const string KeyB = "my_root_b";
        var rootA = SysPath.Combine(SysPath.GetTempPath(), $"{Guid.CreateVersion7():N}{SysPath.DirectorySeparatorChar}");
        var rootB = SysPath.Combine(SysPath.GetTempPath(), $"{Guid.CreateVersion7():N}{SysPath.DirectorySeparatorChar}");
        var rootDefault = SysPath.Combine(SysPath.GetTempPath(), $"{Guid.CreateVersion7():N}{SysPath.DirectorySeparatorChar}");

        // act
        sut.Configure(opts => opts.WithRoot(rootDefault).WithRootFor(KeyA, rootA).WithRootFor(KeyB, rootB));
        sut.Register(hostApplicationBuilder, new HostFeatureContext([], NullLogger.Instance));

        using var provider = hostApplicationBuilder.Services.BuildServiceProvider();
        var fileManagerA = provider.GetKeyedService<IFileManager>(KeyA);
        var fileManagerB = provider.GetKeyedService<IFileManager>(KeyB);
        var fileManagerDefault = provider.GetService<IFileManager>();

        // assert
        Assert.Multiple(
            () => Assert.NotNull(fileManagerA),
            () => Assert.NotNull(fileManagerB),
            () => Assert.NotNull(fileManagerDefault),
            () => Assert.Equal(rootA, string.Concat(fileManagerA!.Root, SysPath.DirectorySeparatorChar)),
            () => Assert.Equal(rootB, string.Concat(fileManagerB!.Root, SysPath.DirectorySeparatorChar)),
            () => Assert.Equal(rootDefault, string.Concat(fileManagerDefault!.Root, SysPath.DirectorySeparatorChar))
        );
    }
}
