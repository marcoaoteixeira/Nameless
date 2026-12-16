using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Nameless.EntityFrameworkCore.Seeder;
using Nameless.Hosting.Features.EntityFrameworkCore;

namespace Nameless.EntityFrameworkCore;

[UnitTest]
public class EntityFrameworkCoreFeatureOptionsTests {
    private sealed class FakeInterceptor : IInterceptor;

    private sealed class FakeDatabaseSeeder : IDatabaseSeeder {
        public int Order => 0;
        public Task ExecuteAsync(DbContext dbContext, bool storeManagementOperation, CancellationToken cancellationToken) {
            return Task.CompletedTask;
        }

        public void Execute(DbContext dbContext, bool storeManagementOperation) { }
    }

    [Fact]
    public void WithUseDbContextFactory_SetsValue() {
        // arrange
        var sut = new EntityFrameworkCoreHostFeatureOptions();

        // act
        var returned = sut.WithUseDbContextFactory(true);

        // assert
        Assert.Multiple(
            () => Assert.Same(sut, returned),
            () => Assert.True(sut.UseDbContextFactory)
        );
    }

    [Fact]
    public void WithDbContextConfiguration_SetsValue() {
        // arrange
        var sut = new EntityFrameworkCoreHostFeatureOptions();
        Action<IServiceProvider, DbContextOptionsBuilder> configure = (_, _) => { };

        // act
        var returned = sut.WithDbContextConfiguration(configure);

        // assert
        Assert.Multiple(
            () => Assert.Same(sut, returned),
            () => Assert.Same(configure, sut.DbContextConfiguration)
        );
    }

    [Fact]
    public void WithInterceptor_Generic_AddsType() {
        // arrange
        var sut = new EntityFrameworkCoreHostFeatureOptions();

        // act
        sut.WithInterceptor<FakeInterceptor>();

        // assert
        Assert.Contains(typeof(FakeInterceptor), sut.Interceptors);
    }

    [Fact]
    public void WithInterceptor_CalledTwiceWithSameType_AddsOnce() {
        // arrange
        var sut = new EntityFrameworkCoreHostFeatureOptions();

        // act
        sut.WithInterceptor<FakeInterceptor>();
        sut.WithInterceptor<FakeInterceptor>();

        // assert
        Assert.Single(sut.Interceptors);
    }

    [Fact]
    public void WithInterceptor_WithTypeNotAssignableFromIInterceptor_Throws() {
        // arrange
        var sut = new EntityFrameworkCoreHostFeatureOptions();

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.WithInterceptor(typeof(string)));
    }

    [Fact]
    public void WithDatabaseSeeder_Generic_AddsType() {
        // arrange
        var sut = new EntityFrameworkCoreHostFeatureOptions().WithUseAssemblyScan(false);

        // act
        sut.WithDatabaseSeeder<FakeDatabaseSeeder>();

        // assert
        Assert.Contains(typeof(FakeDatabaseSeeder), sut.DatabaseSeeders);
    }

    [Fact]
    public void WithDatabaseSeeder_CalledTwiceWithSameType_AddsOnce() {
        // arrange
        var sut = new EntityFrameworkCoreHostFeatureOptions().WithUseAssemblyScan(false);

        // act
        sut.WithDatabaseSeeder<FakeDatabaseSeeder>();
        sut.WithDatabaseSeeder<FakeDatabaseSeeder>();

        // assert
        Assert.Single(sut.DatabaseSeeders);
    }

    [Fact]
    public void WithDatabaseSeeder_WithTypeNotAssignableFromIDatabaseSeeder_Throws() {
        // arrange
        var sut = new EntityFrameworkCoreHostFeatureOptions();

        // act & assert
        Assert.Throws<ArgumentException>(() => sut.WithDatabaseSeeder(typeof(string)));
    }
}
