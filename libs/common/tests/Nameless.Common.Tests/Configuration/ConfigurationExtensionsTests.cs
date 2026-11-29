using Microsoft.Extensions.Configuration;

namespace Nameless.Configuration;

[UnitTest]
public class ConfigurationExtensionsTests {
    // ─── GetSectionFor ──────────────────────────────────────────────────────────
    [ConfigurationSectionKey("Foo")]
    private sealed class FooOptions {
        public string? Value { get; set; }
    }

    [ConfigurationSectionKey("Features:Foo")]
    private sealed class FeaturesFooOptions {
        public string? Value { get; set; }
    }

    private static IConfigurationRoot Build(params (string Key, string Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.Select(v => new KeyValuePair<string, string?>(v.Key, v.Value)))
            .Build();

    [Fact]
    public void Root_ResolvesSectionNameFromAttribute() {
        var config = Build(("Foo:Value", "x"));

        var result = config.GetSectionFor<FooOptions>();

        Assert.Multiple(
            () => Assert.Equal("Foo", result.Path),
            () => Assert.Equal("x", result["Value"])
        );
    }
    
    [Fact]
    public void Root_ResolvesSection_AsCaseInsensitive() {
        var config = Build(("FOO:Value", "x"));
        var result = config.GetSectionFor<FooOptions>();

        Assert.Multiple(
            () => Assert.Equal("Foo", result.Path),
            () => Assert.Equal("x", result["Value"])
        );
    }
    
    [Fact]
    public void CompositeName_FromRoot_ResolvesByPath() {
        var config = Build(("Features:Foo:Value", "x"));
        var result = config.GetSectionFor<FeaturesFooOptions>();

        Assert.Multiple(
            () => Assert.Equal("Features:Foo", result.Path),
            () => Assert.Equal("x", result["Value"])
        );
    }

    [Fact]
    public void MissingSection_ReturnsNonNullSectionThatDoesNotExist() {
        var config = Build(("Other:Value", "x"));
        var result = config.GetSectionFor<FooOptions>();

        Assert.Multiple(
            () => Assert.NotNull(result),
            () => Assert.Equal("Foo", result.Path),
            () => Assert.False(result.Exists())
        );
    }

    // ─── GetOrCreate ──────────────────────────────────────────────────────────

    [Fact]
    public void GetOrCreate_WithMatchingSection_ReturnsBindedOptions() {
        // arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> {
                ["MyOptions:Value"] = "42",
                ["MyOptions:Label"] = "Hello"
            })
            .Build();

        // act
        var opts = config.GetSectionFor<MyOptions>().GetOrCreate<MyOptions>();

        // assert
        Assert.Multiple(
            () => Assert.Equal(42, opts.Value),
            () => Assert.Equal("Hello", opts.Label)
        );
    }

    [Fact]
    public void GetOrCreate_WithMissingSection_ReturnsDefaultInstance() {
        // arrange
        var config = new ConfigurationBuilder().AddInMemoryCollection([])
                                               .Build();

        // act
        var opts = config.GetSectionFor<MyOptions>().GetOrCreate<MyOptions>();

        // assert
        Assert.Multiple(
            () => Assert.NotNull(opts),
            () => Assert.Equal(0, opts.Value)
        );
    }

    [Fact]
    public void GetOrCreate_WithConfigSectionNameAttribute_UsesAttributeName() {
        // arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> {
                ["AttributeSection:Value"] = "99"
            })
            .Build();

        // act
        var opts = config.GetSectionFor<AttributeOptions>().GetOrCreate<AttributeOptions>();

        // assert
        Assert.Equal(99, opts.Value);
    }

    // ─── GetAll ──────────────────────────────────────────────────

    [Fact]
    public void GetAll_WithMultipleChildren_ReturnsDictionary() {
        // arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> {
                ["Workers:WorkerA:IsEnabled"] = "true",
                ["Workers:WorkerA:Interval"] = "00:00:01",
                ["Workers:WorkerB:IsEnabled"] = "false",
                ["Workers:WorkerB:Interval"] = "00:00:02"
            })
            .Build();

        // act
        var opts = config.GetAll<WorkerOptions>();

        // assert
        Assert.Multiple(
            () => Assert.Equal(2, opts.Count),
            () => Assert.True(opts["WorkerA"].IsEnabled),
            () => Assert.False(opts["WorkerB"].IsEnabled)
        );
    }

    // ─── test doubles ─────────────────────────────────────────────────────────

    private sealed class MyOptions {
        public int Value { get; set; }
        public string Label { get; set; } = string.Empty;
    }

    [ConfigurationSectionKey("AttributeSection")]
    private sealed class AttributeOptions {
        public int Value { get; set; }
    }

    [ConfigurationSectionKey("Workers")]
    private sealed class WorkerOptions {
        public bool IsEnabled { get; set; }
        public TimeSpan Interval { get; set; }
    }

    [ConfigurationSectionKey("Fake")]
    private sealed class FakeSection {
        public int Value { get; set; }
    }
}
