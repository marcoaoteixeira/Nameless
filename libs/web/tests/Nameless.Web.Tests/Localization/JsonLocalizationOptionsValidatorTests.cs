using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Nameless.Configuration;

namespace Nameless.Web.Localization;

[UnitTest]
public class JsonLocalizationOptionsValidatorTests {
    [Fact]
    public void Validate_WhenDefaults_ThenSucceeds() {
        // act
        var result = new JsonLocalizationOptionsValidator().Validate(null, new JsonLocalizationOptions());

        // assert
        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("/loc")]
    [InlineData(@"C:\loc")]
    [InlineData("../loc")]
    [InlineData(@"res\..\..\loc")]
    public void Validate_WhenDirectoryIsInvalid_ThenFails(string? directory) {
        // arrange
        var options = new JsonLocalizationOptions { FileDirectoryRelativePath = directory! };

        // act
        var result = new JsonLocalizationOptionsValidator().Validate(null, options);

        // assert
        Assert.Multiple(
            () => Assert.True(result.Failed),
            () => Assert.Contains(nameof(JsonLocalizationOptions.FileDirectoryRelativePath), result.FailureMessage)
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("xx-YY")]
    [InlineData("not a culture")]
    public void Validate_WhenDefaultCultureIsInvalid_ThenFails(string? culture) {
        // arrange
        var options = new JsonLocalizationOptions { DefaultCulture = culture! };

        // act
        var result = new JsonLocalizationOptionsValidator().Validate(null, options);

        // assert
        Assert.Multiple(
            () => Assert.True(result.Failed),
            () => Assert.Contains(nameof(JsonLocalizationOptions.DefaultCulture), result.FailureMessage)
        );
    }

    [Theory]
    [InlineData("pt")]
    [InlineData("pt-BR")]
    [InlineData("en-us")]
    public void Validate_WhenDefaultCultureIsValid_ThenSucceeds(string culture) {
        // arrange
        var options = new JsonLocalizationOptions { DefaultCulture = culture };

        // act
        var result = new JsonLocalizationOptionsValidator().Validate(null, options);

        // assert
        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Bind_WhenSectionExists_ThenReadsValues() {
        // arrange
        var configuration = new ConfigurationBuilder()
                            .AddInMemoryCollection(new Dictionary<string, string?> {
                                ["JsonLocalization:FileDirectoryRelativePath"] = "i18n",
                                ["JsonLocalization:AutoReload"] = "false",
                                ["JsonLocalization:DefaultCulture"] = "pt-BR"
                            })
                            .Build();
        var services = new ServiceCollection();

        // act
        services.RegisterConfigurationOptions<JsonLocalizationOptions, JsonLocalizationOptionsValidator>(configuration);
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<JsonLocalizationOptions>>().Value;

        // assert
        Assert.Multiple(
            () => Assert.Equal("i18n", options.FileDirectoryRelativePath),
            () => Assert.False(options.AutoReload),
            () => Assert.Equal("pt-BR", options.DefaultCulture)
        );
    }
}
