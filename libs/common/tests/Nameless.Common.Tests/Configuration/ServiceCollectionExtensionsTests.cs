using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Nameless.Configuration;

[UnitTest]
public class ServiceCollectionExtensionsTests {
    // ─── Fixtures ───────────────────────────────────────────────────────────────
    private sealed class NoAttributeOptions {
        public string? Value { get; set; }
    }

    [ConfigurationOptions("Features:Foo")]
    private sealed class FooOptions {
        public string? Value { get; set; }
    }

    [ConfigurationOptions("Required", IsRequired = true)]
    private sealed class RequiredOptions {
        public string? Value { get; set; }
    }

    [ConfigurationOptions("Endpoints", UseChildren = true)]
    private sealed class EndpointOptions {
        public string? Url { get; set; }
        public int Timeout { get; set; }
    }

    [ConfigurationOptions("Annotated")]
    private sealed class AnnotatedOptions {
        [Required]
        public string? Name { get; set; }

        [Range(1, 10)]
        public int Count { get; set; } = 1;
    }

    [ConfigurationOptions("Annotated", UseChildren = true)]
    private sealed class AnnotatedChildrenOptions {
        [Required]
        public string? Name { get; set; }
    }

    [ConfigurationOptions("Custom")]
    private sealed class CustomOptions {
        public string? Value { get; set; }
    }

    private sealed class CustomOptionsValidator : IValidateOptions<CustomOptions> {
        public const string ErrorMessage = "Value must be 'valid'.";

        public ValidateOptionsResult Validate(string? name, CustomOptions options) {
            return options.Value == "valid"
                ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail(ErrorMessage);
        }
    }

    private static IConfigurationRoot Build(params (string Key, string Value)[] values) {
        return new ConfigurationBuilder()
               .AddInMemoryCollection(values.Select(v => new KeyValuePair<string, string?>(v.Key, v.Value)))
               .Build();
    }

    private static IEnumerable<NamedConfigureFromConfigurationOptions<TOptions>> GetBindings<TOptions>(IServiceCollection services)
        where TOptions : class {
        return services.Where(descriptor => descriptor.ServiceType == typeof(IConfigureOptions<TOptions>))
                       .Select(descriptor => descriptor.ImplementationInstance)
                       .OfType<NamedConfigureFromConfigurationOptions<TOptions>>();
    }

    private static IEnumerable<ServiceDescriptor> GetValidators<TOptions>(IServiceCollection services)
        where TOptions : class {
        return services.Where(descriptor => descriptor.ServiceType == typeof(IValidateOptions<TOptions>));
    }

    // Validators registered by implementation type (i.e. a TValidateOptions),
    // as opposed to the instance/factory registered by ValidateDataAnnotations.
    private static IEnumerable<ServiceDescriptor> GetTypedValidators<TOptions>(IServiceCollection services)
        where TOptions : class {
        return GetValidators<TOptions>(services).Where(descriptor => descriptor.ImplementationType is not null);
    }

    // ─── Guard clauses ──────────────────────────────────────────────────────────
    [Fact]
    public void WhenConfigurationIsNull_ThenThrowsArgumentNullException() {
        var services = new ServiceCollection();

        Assert.Throws<ArgumentNullException>(
            () => services.RegisterConfigurationOptions<FooOptions>(configuration: null!)
        );
    }

    // ─── Section key resolution ─────────────────────────────────────────────────
    [Fact]
    public void WhenAttributeIsPresent_ThenBindsSectionDefinedBySectionKey() {
        var config = Build(("Features:Foo:Value", "from-attribute"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<FooOptions>(config);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<FooOptions>>();

        Assert.Equal("from-attribute", options.Value.Value);
    }

    [Fact]
    public void WhenAttributeIsNotPresent_ThenBindsSectionNamedAfterOptionsType() {
        var config = Build(
            (nameof(NoAttributeOptions) + ":Value", "from-type-name")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<NoAttributeOptions>(config);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<NoAttributeOptions>>();

        Assert.Equal("from-type-name", options.Value.Value);
    }

    [Fact]
    public void WhenSectionDoesNotExistAndIsNotRequired_ThenRegistersOptionsWithDefaultValues() {
        var config = Build(("Other:Value", "x"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<FooOptions>(config);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<FooOptions>>();

        Assert.Null(options.Value.Value);
    }

    // ─── IsRequired ─────────────────────────────────────────────────────────────
    [Fact]
    public void WhenIsRequiredAndSectionDoesNotExist_ThenThrowsMissingConfigurationSectionException() {
        var config = Build(("Other:Value", "x"));
        var services = new ServiceCollection();

        var exception = Assert.Throws<MissingConfigurationSectionException>(
            () => services.RegisterConfigurationOptions<RequiredOptions>(config)
        );

        Assert.Equal("Required", exception.SectionKey);
    }

    [Fact]
    public void WhenIsRequiredAndSectionExists_ThenRegistersOptions() {
        var config = Build(("Required:Value", "present"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<RequiredOptions>(config);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<RequiredOptions>>();

        Assert.Equal("present", options.Value.Value);
    }

    // ─── UseChildren ────────────────────────────────────────────────────────────
    [Fact]
    public void WhenUseChildrenIsFalse_ThenRegistersSingleDefaultNamedOptions() {
        var config = Build(
            ("Features:Foo:Value", "x"),
            ("Features:Foo:Child:Value", "y")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<FooOptions>(config);

        var binding = Assert.Single(GetBindings<FooOptions>(services));

        Assert.Equal(Options.DefaultName, binding.Name);
    }

    [Fact]
    public void WhenUseChildrenIsTrue_ThenRegistersOneNamedOptionsPerChildSection() {
        var config = Build(
            ("Endpoints:Primary:Url", "https://primary"),
            ("Endpoints:Primary:Timeout", "10"),
            ("Endpoints:Secondary:Url", "https://secondary"),
            ("Endpoints:Secondary:Timeout", "20")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<EndpointOptions>(config);

        var names = GetBindings<EndpointOptions>(services).Select(binding => binding.Name)
                                                          .Order(StringComparer.Ordinal);

        Assert.Equal(["Primary", "Secondary"], names);
    }

    [Fact]
    public void WhenUseChildrenIsTrue_ThenEachChildIsResolvableThroughOptionsMonitor() {
        var config = Build(
            ("Endpoints:Primary:Url", "https://primary"),
            ("Endpoints:Primary:Timeout", "10"),
            ("Endpoints:Secondary:Url", "https://secondary"),
            ("Endpoints:Secondary:Timeout", "20")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<EndpointOptions>(config);

        using var provider = services.BuildServiceProvider();
        var monitor = provider.GetRequiredService<IOptionsMonitor<EndpointOptions>>();
        var primary = monitor.Get("Primary");
        var secondary = monitor.Get("Secondary");

        Assert.Multiple(
            () => Assert.Equal("https://primary", primary.Url),
            () => Assert.Equal(10, primary.Timeout),
            () => Assert.Equal("https://secondary", secondary.Url),
            () => Assert.Equal(20, secondary.Timeout)
        );
    }

    [Fact]
    public void WhenUseChildrenIsTrueAndChildDoesNotRepresentOptions_ThenBindsDefaultValues() {
        var config = Build(
            ("Endpoints:Broken:Unrelated", "value"),
            ("Endpoints:Broken:Another", "value")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<EndpointOptions>(config);

        using var provider = services.BuildServiceProvider();
        var broken = provider.GetRequiredService<IOptionsMonitor<EndpointOptions>>().Get("Broken");

        Assert.Multiple(
            () => Assert.Null(broken.Url),
            () => Assert.Equal(0, broken.Timeout)
        );
    }

    [Fact]
    public void WhenUseChildrenIsTrueAndSectionHasNoChildren_ThenRegistersNoOptionsBinding() {
        var config = Build(("Other:Value", "x"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<EndpointOptions>(config);

        Assert.Empty(GetBindings<EndpointOptions>(services));
    }

    // ─── DataAnnotations ────────────────────────────────────────────────────────
    [Fact]
    public void WhenDataAnnotationsAreSatisfied_ThenResolvesOptions() {
        var config = Build(
            ("Annotated:Name", "name"),
            ("Annotated:Count", "5")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedOptions>(config, validateOnStart: false);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<AnnotatedOptions>>().Value;

        Assert.Multiple(
            () => Assert.Equal("name", options.Name),
            () => Assert.Equal(5, options.Count)
        );
    }

    [Fact]
    public void WhenDataAnnotationsAreViolated_ThenThrowsOptionsValidationExceptionOnResolve() {
        var config = Build(("Annotated:Count", "50"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedOptions>(config, validateOnStart: false);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<AnnotatedOptions>>();

        var exception = Assert.Throws<OptionsValidationException>(() => options.Value);

        Assert.Multiple(
            () => Assert.Contains(exception.Failures, failure => failure.Contains(nameof(AnnotatedOptions.Name), StringComparison.Ordinal)),
            () => Assert.Contains(exception.Failures, failure => failure.Contains(nameof(AnnotatedOptions.Count), StringComparison.Ordinal))
        );
    }

    [Fact]
    public void WhenDataAnnotationsAreDisabled_ThenViolationsAreNotValidated() {
        var config = Build(("Annotated:Count", "50"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedOptions>(config, validateOnStart: false, validateDataAnnotations: false);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<AnnotatedOptions>>().Value;

        Assert.Multiple(
            () => Assert.Null(options.Name),
            () => Assert.Equal(50, options.Count)
        );
    }

    [Fact]
    public async Task WhenDataAnnotationsAreDisabledAndValidateOnStartIsTrue_ThenStartupValidationDoesNotThrow() {
        var config = Build(("Annotated:Count", "50"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedOptions>(config, validateOnStart: true, validateDataAnnotations: false);

        using var provider = services.BuildServiceProvider();
        var validator = provider.GetService<IAsyncStartupValidator>();

        var exception = validator is null
            ? null
            : await Record.ExceptionAsync(
                async () => await validator.ValidateAsync(TestContext.Current.CancellationToken)
            );

        Assert.Null(exception);
    }

    [Fact]
    public void WhenUseChildrenIsTrueAndChildViolatesDataAnnotations_ThenOnlyThatChildFailsValidation() {
        var config = Build(
            ("Annotated:Valid:Name", "name"),
            ("Annotated:Invalid:Other", "value")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedChildrenOptions>(config, validateOnStart: false);

        using var provider = services.BuildServiceProvider();
        var monitor = provider.GetRequiredService<IOptionsMonitor<AnnotatedChildrenOptions>>();

        Assert.Multiple(
            () => Assert.Equal("name", monitor.Get("Valid").Name),
            () => Assert.Throws<OptionsValidationException>(() => monitor.Get("Invalid"))
        );
    }

    // ─── IValidateOptions<TOptions> ─────────────────────────────────────────────
    [Fact]
    public void WhenValidatorIsProvided_ThenRegistersSpecifiedValidator() {
        var config = Build(("Custom:Value", "valid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config);

        var validator = Assert.Single(GetTypedValidators<CustomOptions>(services));

        Assert.Multiple(
            () => Assert.Equal(typeof(CustomOptionsValidator), validator.ImplementationType),
            () => Assert.Equal(ServiceLifetime.Singleton, validator.Lifetime)
        );
    }

    [Fact]
    public void WhenValidatorIsNotProvidedAndDataAnnotationsAreDisabled_ThenNoValidateOptionsServiceIsRegistered() {
        var config = Build(("Custom:Value", "valid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions>(config, validateDataAnnotations: false);

        Assert.Empty(GetValidators<CustomOptions>(services));
    }

    [Fact]
    public void WhenValidatorIsNotProvided_ThenNoValidatorTypeIsRegistered() {
        var config = Build(("Custom:Value", "valid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions>(config);

        // Only the DataAnnotations validation may exist; never a validator
        // type (not even the internal NullValidateOptions<T>).
        Assert.Empty(GetTypedValidators<CustomOptions>(services));
    }

    [Fact]
    public void WhenValidatorIsProvidedAndDataAnnotationsAreDisabled_ThenOnlySpecifiedValidatorIsRegistered() {
        var config = Build(("Custom:Value", "valid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config, validateDataAnnotations: false);

        var validator = Assert.Single(GetValidators<CustomOptions>(services));

        Assert.Equal(typeof(CustomOptionsValidator), validator.ImplementationType);
    }

    [Fact]
    public void WhenCalledWithoutValidatorThenWithValidator_ThenRegistersSpecifiedValidatorOnce() {
        var config = Build(("Custom:Value", "invalid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions>(config, validateOnStart: false, validateDataAnnotations: false);

        Assert.Empty(GetValidators<CustomOptions>(services));

        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config, validateOnStart: false, validateDataAnnotations: false);
        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config, validateOnStart: false, validateDataAnnotations: false);

        var validator = Assert.Single(GetValidators<CustomOptions>(services));

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<CustomOptions>>();
        var exception = Assert.Throws<OptionsValidationException>(() => options.Value);

        Assert.Multiple(
            () => Assert.Equal(typeof(CustomOptionsValidator), validator.ImplementationType),
            () => Assert.Single(GetBindings<CustomOptions>(services)),
            () => Assert.Single(exception.Failures, failure => failure == CustomOptionsValidator.ErrorMessage)
        );
    }

    [Fact]
    public void WhenValidatorIsProvidedAndOptionsAreValid_ThenResolvesOptions() {
        var config = Build(("Custom:Value", "valid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config, validateOnStart: false);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<CustomOptions>>();

        Assert.Equal("valid", options.Value.Value);
    }

    [Fact]
    public void WhenValidatorIsProvidedAndOptionsAreInvalid_ThenThrowsOptionsValidationExceptionOnResolve() {
        var config = Build(("Custom:Value", "invalid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config, validateOnStart: false);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<CustomOptions>>();

        var exception = Assert.Throws<OptionsValidationException>(() => options.Value);

        Assert.Contains(CustomOptionsValidator.ErrorMessage, exception.Failures);
    }

    // ─── Idempotency ────────────────────────────────────────────────────────────
    [Fact]
    public void WhenCalledMultipleTimes_ThenOptionsBindingIsRegisteredOnce() {
        var config = Build(("Features:Foo:Value", "x"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<FooOptions>(config);
        services.RegisterConfigurationOptions<FooOptions>(config);

        Assert.Multiple(
            () => Assert.Single(GetBindings<FooOptions>(services)),
            () => Assert.Single(GetValidators<FooOptions>(services))
        );
    }

    [Fact]
    public void WhenCalledMultipleTimesWithUseChildren_ThenEachChildBindingIsRegisteredOnce() {
        var config = Build(
            ("Endpoints:Primary:Url", "https://primary"),
            ("Endpoints:Secondary:Url", "https://secondary")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<EndpointOptions>(config);
        services.RegisterConfigurationOptions<EndpointOptions>(config);

        var names = GetBindings<EndpointOptions>(services).Select(binding => binding.Name)
                                                          .Order(StringComparer.Ordinal);

        Assert.Equal(["Primary", "Secondary"], names);
    }

    [Fact]
    public void WhenCalledMultipleTimesWithValidator_ThenValidatorIsRegisteredOnce() {
        var config = Build(("Custom:Value", "valid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config);
        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config);

        var validators = GetValidators<CustomOptions>(services).ToArray();

        Assert.Multiple(
            () => Assert.Single(validators, descriptor => descriptor.ImplementationType == typeof(CustomOptionsValidator)),
            () => Assert.Equal(2, validators.Length) // custom validator + data annotations validator
        );
    }

    [Fact]
    public void WhenCalledMultipleTimesAndSectionDoesNotExist_ThenValidationIsRegisteredOnce() {
        var config = Build(("Other:Value", "x"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<FooOptions>(config);
        services.RegisterConfigurationOptions<FooOptions>(config);

        Assert.Single(GetValidators<FooOptions>(services));
    }

    // ─── ValidateOnStart ────────────────────────────────────────────────────────
    [Fact]
    public async Task WhenValidateOnStartIsTrueAndOptionsAreInvalid_ThenStartupValidatorThrows() {
        var config = Build(("Annotated:Count", "5"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedOptions>(config, validateOnStart: true);

        using var provider = services.BuildServiceProvider();
        var validator = provider.GetRequiredService<IAsyncStartupValidator>();

        await Assert.ThrowsAsync<OptionsValidationException>(
            async () => await validator.ValidateAsync(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task WhenValidateOnStartIsOmitted_ThenOptionsAreValidatedOnStart() {
        var config = Build(("Custom:Value", "invalid"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<CustomOptions, CustomOptionsValidator>(config);

        using var provider = services.BuildServiceProvider();
        var validator = provider.GetRequiredService<IAsyncStartupValidator>();

        await Assert.ThrowsAsync<OptionsValidationException>(
            async () => await validator.ValidateAsync(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task WhenValidateOnStartIsTrueAndOptionsAreValid_ThenStartupValidatorDoesNotThrow() {
        var config = Build(("Annotated:Name", "name"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedOptions>(config, validateOnStart: true);

        using var provider = services.BuildServiceProvider();
        var validator = provider.GetRequiredService<IAsyncStartupValidator>();

        var exception = await Record.ExceptionAsync(
            async () => await validator.ValidateAsync(TestContext.Current.CancellationToken)
        );

        Assert.Null(exception);
    }

    [Fact]
    public async Task WhenValidateOnStartIsTrueAndChildIsInvalid_ThenStartupValidatorThrows() {
        var config = Build(
            ("Annotated:Valid:Name", "name"),
            ("Annotated:Invalid:Other", "value")
        );
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedChildrenOptions>(config, validateOnStart: true);

        using var provider = services.BuildServiceProvider();
        var validator = provider.GetRequiredService<IAsyncStartupValidator>();

        await Assert.ThrowsAsync<OptionsValidationException>(
            async () => await validator.ValidateAsync(TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public void WhenValidateOnStartIsFalse_ThenStartupValidatorIsNotRegistered() {
        var config = Build(("Annotated:Count", "5"));
        var services = new ServiceCollection();

        services.RegisterConfigurationOptions<AnnotatedOptions>(config, validateOnStart: false);

        using var provider = services.BuildServiceProvider();

        Assert.Null(provider.GetService<IAsyncStartupValidator>());
    }
}
