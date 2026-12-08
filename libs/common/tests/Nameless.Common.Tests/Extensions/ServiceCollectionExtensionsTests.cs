using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nameless.Configuration;

namespace Nameless.Extensions;

[UnitTest]
public class ServiceCollectionExtensionsTests {
    // ─── ConfigureOptionsFor<TOptions> ───────────────────────────────────────

    [Fact]
    public void ConfigureOptionsFor_WithNullConfiguration_ThrowsArgumentNullException() {
        // arrange
        var services = new ServiceCollection();

        // act & assert
        Assert.Throws<ArgumentNullException>(
            () => services.ConfigureOptionsFor<SampleOptions>(configuration: null!)
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WhenSectionIsMissing_ThrowsMissingConfigurationException() {
        // arrange
        var config = CreateConfiguration(new() {
            ["OtherSection:Value"] = "1"
        });
        var services = new ServiceCollection();

        // act & assert
        Assert.Throws<MissingConfigurationException>(
            () => services.ConfigureOptionsFor<SampleOptions>(config)
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WithChildrenAttribute_WhenSectionIsMissing_ThrowsMissingConfigurationException() {
        // arrange
        var config = CreateConfiguration(new() {
            ["OtherSection:Value"] = "1"
        });
        var services = new ServiceCollection();

        // act & assert
        Assert.Throws<MissingConfigurationException>(
            () => services.ConfigureOptionsFor<ChildrenOptions>(config)
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WithoutAttribute_BindsTypeNameSectionToDefaultOptions() {
        // arrange
        var config = CreateConfiguration(new() {
            ["SampleOptions:Value"] = "77"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<SampleOptions>(config);
        using var provider = services.BuildServiceProvider();
        var opts = provider.GetRequiredService<IOptions<SampleOptions>>().Value;

        // assert
        Assert.Multiple(
            () => Assert.Equal(77, opts.Value),
            () => Assert.Equal([Options.DefaultName], GetBoundOptionsNames<SampleOptions>(services))
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WithAttribute_BindsAttributeKeySectionToDefaultOptions() {
        // arrange
        var config = CreateConfiguration(new() {
            ["CustomSection:Value"] = "55"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<AttributedOptions>(config);
        using var provider = services.BuildServiceProvider();
        var opts = provider.GetRequiredService<IOptions<AttributedOptions>>().Value;

        // assert
        Assert.Multiple(
            () => Assert.Equal(55, opts.Value),
            () => Assert.Equal([Options.DefaultName], GetBoundOptionsNames<AttributedOptions>(services))
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WithAttributeWithoutUseChildren_DoesNotConfigureNamedOptionsForChildren() {
        // arrange
        var config = CreateConfiguration(new() {
            ["CustomSection:Value"] = "55"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<AttributedOptions>(config);
        using var provider = services.BuildServiceProvider();
        var monitor = provider.GetRequiredService<IOptionsMonitor<AttributedOptions>>();

        // assert
        Assert.Multiple(
            () => Assert.Equal(55, monitor.CurrentValue.Value),
            () => Assert.Equal(0, monitor.Get("Value").Value)
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WithAttributeKeyAsPath_BindsNestedSection() {
        // arrange
        var config = CreateConfiguration(new() {
            ["Parent:Child:Value"] = "12"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<PathOptions>(config);
        using var provider = services.BuildServiceProvider();
        var opts = provider.GetRequiredService<IOptions<PathOptions>>().Value;

        // assert
        Assert.Equal(12, opts.Value);
    }

    [Fact]
    public void ConfigureOptionsFor_WithParentSection_ResolvesOptionsSectionRelativeToIt() {
        // arrange
        var config = CreateConfiguration(new() {
            ["Parent:SampleOptions:Value"] = "33"
        });
        var section = config.GetSection("Parent");
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<SampleOptions>(section);
        using var provider = services.BuildServiceProvider();
        var opts = provider.GetRequiredService<IOptions<SampleOptions>>().Value;

        // assert
        Assert.Equal(33, opts.Value);
    }

    [Fact]
    public void ConfigureOptionsFor_WithUseChildren_ConfiguresNamedOptionsForEachChild() {
        // arrange
        var config = CreateConfiguration(new() {
            ["Children:First:Value"] = "1",
            ["Children:Second:Value"] = "2"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<ChildrenOptions>(config);
        using var provider = services.BuildServiceProvider();
        var monitor = provider.GetRequiredService<IOptionsMonitor<ChildrenOptions>>();

        // assert
        Assert.Multiple(
            () => Assert.Equal(1, monitor.Get("First").Value),
            () => Assert.Equal(2, monitor.Get("Second").Value),
            () => Assert.Equal(["First", "Second"], GetBoundOptionsNames<ChildrenOptions>(services).Order())
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WithUseChildren_DoesNotBindDefaultOptions() {
        // arrange
        var config = CreateConfiguration(new() {
            ["Children:First:Value"] = "1"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<ChildrenOptions>(config);
        using var provider = services.BuildServiceProvider();
        var opts = provider.GetRequiredService<IOptions<ChildrenOptions>>().Value;

        // assert
        Assert.Multiple(
            () => Assert.Equal(0, opts.Value),
            () => Assert.DoesNotContain(Options.DefaultName, GetBoundOptionsNames<ChildrenOptions>(services))
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WithUseChildren_WhenSectionHasNoChildren_ConfiguresNoOptions() {
        // arrange
        // A section without children only "exists" when it has a value.
        var config = CreateConfiguration(new() {
            ["Children"] = string.Empty
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<ChildrenOptions>(config);

        // assert
        Assert.Empty(GetBoundOptionsNames<ChildrenOptions>(services));
    }

    [Fact]
    public void ConfigureOptionsFor_WhenCalledMultipleTimes_BindsDefaultOptionsOnlyOnce() {
        // arrange
        var config = CreateConfiguration(new() {
            ["CollectionOptions:Items:0"] = "a",
            ["CollectionOptions:Items:1"] = "b"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<CollectionOptions>(config);
        services.ConfigureOptionsFor<CollectionOptions>(config);
        using var provider = services.BuildServiceProvider();
        var opts = provider.GetRequiredService<IOptions<CollectionOptions>>().Value;

        // assert
        Assert.Multiple(
            // binding twice would append the collection items twice
            () => Assert.Equal(["a", "b"], opts.Items),
            () => Assert.Equal([Options.DefaultName], GetBoundOptionsNames<CollectionOptions>(services))
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WithUseChildren_WhenCalledMultipleTimes_BindsEachNamedOptionsOnlyOnce() {
        // arrange
        var config = CreateConfiguration(new() {
            ["ChildrenCollection:First:Items:0"] = "a",
            ["ChildrenCollection:Second:Items:0"] = "b"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<ChildrenCollectionOptions>(config);
        services.ConfigureOptionsFor<ChildrenCollectionOptions>(config);
        using var provider = services.BuildServiceProvider();
        var monitor = provider.GetRequiredService<IOptionsMonitor<ChildrenCollectionOptions>>();

        // assert
        Assert.Multiple(
            () => Assert.Equal(["a"], monitor.Get("First").Items),
            () => Assert.Equal(["b"], monitor.Get("Second").Items),
            () => Assert.Equal(["First", "Second"], GetBoundOptionsNames<ChildrenCollectionOptions>(services).Order())
        );
    }

    [Fact]
    public void ConfigureOptionsFor_WhenReloaded_ReflectsNewValues() {
        // arrange
        var config = CreateConfiguration(new() {
            ["SampleOptions:Value"] = "1"
        });
        var services = new ServiceCollection();
        services.ConfigureOptionsFor<SampleOptions>(config);
        using var provider = services.BuildServiceProvider();
        var monitor = provider.GetRequiredService<IOptionsMonitor<SampleOptions>>();
        var before = monitor.CurrentValue.Value;

        // act
        config["SampleOptions:Value"] = "2";
        config.Reload();

        // assert
        Assert.Multiple(
            () => Assert.Equal(1, before),
            () => Assert.Equal(2, monitor.CurrentValue.Value)
        );
    }

    // ─── ConfigureOptionsFor<TOptions, TValidateOptions> ─────────────────────

    [Fact]
    public void ConfigureOptionsForWithValidator_WithNullConfiguration_ThrowsArgumentNullException() {
        // arrange
        var services = new ServiceCollection();

        // act & assert
        Assert.Throws<ArgumentNullException>(
            () => services.ConfigureOptionsFor<SampleOptions, PositiveValueValidator>(configuration: null!)
        );
    }

    [Fact]
    public void ConfigureOptionsForWithValidator_WhenSectionIsMissing_ThrowsAndDoesNotRegisterValidator() {
        // arrange
        var config = CreateConfiguration(new() {
            ["OtherSection:Value"] = "1"
        });
        var services = new ServiceCollection();

        // act
        var exception = Record.Exception(
            () => services.ConfigureOptionsFor<SampleOptions, PositiveValueValidator>(config)
        );

        // assert
        Assert.Multiple(
            () => Assert.IsType<MissingConfigurationException>(exception),
            () => Assert.DoesNotContain(services, descriptor => descriptor.ServiceType == typeof(IValidateOptions<SampleOptions>))
        );
    }

    [Fact]
    public void ConfigureOptionsForWithValidator_WithValidOptions_BindsAndPassesValidation() {
        // arrange
        var config = CreateConfiguration(new() {
            ["SampleOptions:Value"] = "10"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<SampleOptions, PositiveValueValidator>(config);
        using var provider = services.BuildServiceProvider();

        // assert
        Assert.Multiple(
            () => Assert.Equal(10, provider.GetRequiredService<IOptions<SampleOptions>>().Value.Value),
            () => provider.GetRequiredService<IAsyncStartupValidator>().ValidateAsync(TestContext.Current.CancellationToken).GetAwaiter().GetResult()
        );
    }

    [Fact]
    public async Task ConfigureOptionsForWithValidator_WithInvalidOptions_FailsOnStartupValidation() {
        // arrange
        var config = CreateConfiguration(new() {
            ["SampleOptions:Value"] = "-1"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<SampleOptions, PositiveValueValidator>(config);
        await using var provider = services.BuildServiceProvider();
        var validator = provider.GetRequiredService<IAsyncStartupValidator>();

        // assert
        await Assert.ThrowsAsync<OptionsValidationException>(async () => await validator.ValidateAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public void ConfigureOptionsForWithValidator_WithUseChildren_ValidatesEachNamedOptions() {
        // arrange
        var config = CreateConfiguration(new() {
            ["Children:Valid:Value"] = "1",
            ["Children:Invalid:Value"] = "-1"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<ChildrenOptions, ChildrenPositiveValueValidator>(config);
        using var provider = services.BuildServiceProvider();
        var monitor = provider.GetRequiredService<IOptionsMonitor<ChildrenOptions>>();
        var validator = provider.GetRequiredService<IAsyncStartupValidator>();

        // assert
        Assert.Multiple(
            () => Assert.Equal(1, monitor.Get("Valid").Value),
            () => {
                var ex = Assert.Throws<OptionsValidationException>(() => monitor.Get("Invalid"));
                Assert.Equal("Invalid", ex.OptionsName);
            },
            () => Assert.Throws<OptionsValidationException>(() => validator.ValidateAsync(TestContext.Current.CancellationToken).GetAwaiter().GetResult())
        );
    }

    [Fact]
    public void ConfigureOptionsForWithValidator_WhenCalledMultipleTimes_RegistersValidatorAndBindsOnlyOnce() {
        // arrange
        var config = CreateConfiguration(new() {
            ["SampleOptions:Value"] = "10"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<SampleOptions, PositiveValueValidator>(config);
        services.ConfigureOptionsFor<SampleOptions, PositiveValueValidator>(config);
        using var provider = services.BuildServiceProvider();

        // assert
        Assert.Multiple(
            () => Assert.Single(services, descriptor => descriptor.ServiceType == typeof(IValidateOptions<SampleOptions>)),
            () => Assert.Single(provider.GetServices<IValidateOptions<SampleOptions>>()),
            () => Assert.Equal([Options.DefaultName], GetBoundOptionsNames<SampleOptions>(services))
        );
    }

    [Fact]
    public void ConfigureOptionsForWithValidator_AfterConfigureOptionsFor_DoesNotBindAgain() {
        // arrange
        var config = CreateConfiguration(new() {
            ["CollectionOptions:Items:0"] = "a"
        });
        var services = new ServiceCollection();

        // act
        services.ConfigureOptionsFor<CollectionOptions>(config);
        services.ConfigureOptionsFor<CollectionOptions, AlwaysValidValidator<CollectionOptions>>(config);
        using var provider = services.BuildServiceProvider();
        var opts = provider.GetRequiredService<IOptions<CollectionOptions>>().Value;

        // assert
        Assert.Multiple(
            () => Assert.Equal(["a"], opts.Items),
            () => Assert.Single(services, descriptor => descriptor.ServiceType == typeof(IValidateOptions<CollectionOptions>))
        );
    }

    // ─── helpers ──────────────────────────────────────────────────────────────

    private static IConfigurationRoot CreateConfiguration(Dictionary<string, string?> values) {
        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }

    private static string[] GetBoundOptionsNames<TOptions>(IServiceCollection services) where TOptions : class {
        return [
            .. services.Where(descriptor => !descriptor.IsKeyedService &&
                                            descriptor.ServiceType == typeof(IConfigureOptions<TOptions>))
                       .Select(descriptor => descriptor.ImplementationInstance)
                       .OfType<NamedConfigureFromConfigurationOptions<TOptions>>()
                       .Select(configureOptions => configureOptions.Name ?? Options.DefaultName)
        ];
    }

    // ─── test doubles ─────────────────────────────────────────────────────────

    private sealed class SampleOptions {
        public int Value { get; set; }
    }

    [ConfigurationSectionKey("CustomSection")]
    private sealed class AttributedOptions {
        public int Value { get; set; }
    }

    [ConfigurationSectionKey("Parent:Child")]
    private sealed class PathOptions {
        public int Value { get; set; }
    }

    [ConfigurationSectionKey("Children", UseChildren = true)]
    private sealed class ChildrenOptions {
        public int Value { get; set; }
    }

    private sealed class CollectionOptions {
        public List<string> Items { get; set; } = [];
    }

    [ConfigurationSectionKey("ChildrenCollection", UseChildren = true)]
    private sealed class ChildrenCollectionOptions {
        public List<string> Items { get; set; } = [];
    }

    private sealed class PositiveValueValidator : IValidateOptions<SampleOptions> {
        public ValidateOptionsResult Validate(string? name, SampleOptions options) {
            return options.Value > 0
                ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail($"{nameof(SampleOptions.Value)} must be positive.");
        }
    }

    private sealed class ChildrenPositiveValueValidator : IValidateOptions<ChildrenOptions> {
        public ValidateOptionsResult Validate(string? name, ChildrenOptions options) {
            return options.Value > 0
                ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail($"{nameof(ChildrenOptions.Value)} must be positive.");
        }
    }

    private sealed class AlwaysValidValidator<TOptions> : IValidateOptions<TOptions> where TOptions : class {
        public ValidateOptionsResult Validate(string? name, TOptions options) {
            return ValidateOptionsResult.Success;
        }
    }
}
