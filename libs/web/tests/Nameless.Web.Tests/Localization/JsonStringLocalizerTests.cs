using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Nameless.Web.Fakes;
using Nameless.Web.Localization.Fixtures;

namespace Nameless.Web.Localization;

[UnitTest]
public class JsonStringLocalizerTests : IDisposable {
    private const string Section = "Nameless.Web.Localization.Fixtures.Counter";

    private readonly FakeTimeProvider _time = new();
    private readonly ListLogger<JsonStringLocalizer> _logger = new();
    private readonly InMemoryFileProvider _provider;
    private readonly JsonLocalizationStore _store;
    private readonly JsonStringLocalizerFactory _factory;

    public JsonStringLocalizerTests() {
        _provider = new InMemoryFileProvider()
                    .WithFile("loc/en.json", LocalizationFile.Of(Section, ("OnlyEn", "en")))
                    .WithFile("loc/en-US.json", LocalizationFile.Of(Section, ("C", "en-US C"), ("Hello", "Hello"), ("Count", "Count: {0}"), ("Bad", "{1}")))
                    .WithFile("loc/pt.json", LocalizationFile.Of(Section, ("B", "pt B"), ("Hello", "Olá pt")))
                    .WithFile("loc/pt-BR.json", LocalizationFile.Of(Section, ("A", "pt-BR A"), ("Hello", "Olá"), ("Empty", "")));
        _store = new JsonLocalizationStore(
            _provider,
            Options.Create(new JsonLocalizationOptions()),
            _time,
            new ListLogger<JsonLocalizationStore>(),
            JsonLocalizationStore.DefaultReloadDelay
        );
        _factory = new JsonStringLocalizerFactory(_store, _logger);
    }

    public void Dispose() {
        _store.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public void Indexer_WhenKeyExistsInCurrentCulture_ThenReturnsIt() {
        // arrange
        using var scope = new UICultureScope("pt-BR");
        var sut = _factory.Create(typeof(Counter));

        // act
        var actual = sut["Hello"];

        // assert
        Assert.Multiple(
            () => Assert.Equal("Olá", actual.Value),
            () => Assert.False(actual.ResourceNotFound),
            () => Assert.Equal(Section, actual.SearchedLocation)
        );
    }

    [Theory]
    [InlineData("A", "pt-BR A")]
    [InlineData("B", "pt B")]
    [InlineData("C", "en-US C")]
    [InlineData("OnlyEn", "en")]
    public void Indexer_WhenKeyIsMissingInCurrentCulture_ThenFallsBackPerKey(string key, string expected) {
        // arrange
        using var scope = new UICultureScope("pt-BR");
        var sut = _factory.Create(typeof(Counter));

        // act & assert
        Assert.Equal(expected, sut[key].Value);
    }

    [Theory]
    [InlineData("fr-FR")]
    [InlineData("en")]
    [InlineData("en-US")]
    public void Indexer_WhenCultureHasNoFileOrIsInChain_ThenUsesDefault(string culture) {
        // arrange
        using var scope = new UICultureScope(culture);
        var sut = _factory.Create(typeof(Counter));

        // act & assert
        Assert.Equal("en-US C", sut["C"].Value);
    }

    [Fact]
    public void Indexer_WhenCurrentCultureIsInvariant_ThenUsesDefault() {
        // arrange
        using var scope = new UICultureScope(string.Empty);
        var sut = _factory.Create(typeof(Counter));

        // act & assert
        Assert.Equal("Hello", sut["Hello"].Value);
    }

    [Fact]
    public void Indexer_WhenTextIsEmpty_ThenReturnsEmptyWithoutFallback() {
        // arrange
        using var scope = new UICultureScope("pt-BR");
        var sut = _factory.Create(typeof(Counter));

        // act
        var actual = sut["Empty"];

        // assert
        Assert.Multiple(
            () => Assert.Equal(string.Empty, actual.Value),
            () => Assert.False(actual.ResourceNotFound)
        );
    }

    [Fact]
    public void Indexer_WhenKeyIsMissingEverywhere_ThenReturnsNameAndLogsWarning() {
        // arrange
        using var scope = new UICultureScope("pt-BR");
        var sut = _factory.Create(typeof(Counter));

        // act
        var actual = sut["Missing"];

        // assert
        Assert.Multiple(
            () => Assert.Equal("Missing", actual.Value),
            () => Assert.True(actual.ResourceNotFound),
            () => Assert.Equal(Section, actual.SearchedLocation),
            () => Assert.Equal(1, _logger.Count(LogLevel.Warning))
        );
    }

    [Fact]
    public void Indexer_WhenNameIsNull_ThenThrows() {
        // arrange
        var sut = _factory.Create(typeof(Counter));

        // act & assert
        Assert.Throws<ArgumentNullException>(() => sut[null!]);
    }

    [Fact]
    public void IndexerWithArguments_ThenFormatsWithCurrentCulture() {
        // arrange
        using var scope = new UICultureScope("en-US", culture: "pt-BR");
        var sut = _factory.Create(typeof(Counter));

        // act & assert
        Assert.Equal("Count: 1234,5", sut["Count", 1234.5].Value);
    }

    [Fact]
    public void IndexerWithArguments_WhenKeyIsMissing_ThenFormatsName() {
        // arrange
        using var scope = new UICultureScope("en-US");
        var sut = _factory.Create(typeof(Counter));

        // act
        var actual = sut["Hi {0}", "Ana"];

        // assert
        Assert.Multiple(
            () => Assert.Equal("Hi Ana", actual.Value),
            () => Assert.True(actual.ResourceNotFound)
        );
    }

    [Fact]
    public void IndexerWithArguments_WhenFormatDoesNotMatch_ThenThrowsFormatException() {
        // arrange
        using var scope = new UICultureScope("en-US");
        var sut = _factory.Create(typeof(Counter));

        // act & assert
        Assert.Throws<FormatException>(() => sut["Bad", "only one"]);
    }

    [Fact]
    public void GetAllStrings_WhenNotIncludingParents_ThenReturnsCurrentCultureOnly() {
        // arrange
        using var scope = new UICultureScope("pt-BR");
        var sut = _factory.Create(typeof(Counter));

        // act
        var actual = sut.GetAllStrings(includeParentCultures: false).Select(item => item.Name).Order();

        // assert
        Assert.Equal(["A", "Empty", "Hello"], actual);
    }

    [Fact]
    public void GetAllStrings_WhenIncludingParents_ThenMergesChainWithMostSpecificFirst() {
        // arrange
        using var scope = new UICultureScope("pt-BR");
        var sut = _factory.Create(typeof(Counter));

        // act
        var actual = sut.GetAllStrings(includeParentCultures: true).ToDictionary(item => item.Name, item => item.Value);

        // assert
        Assert.Multiple(
            () => Assert.Equal(["A", "B", "Bad", "C", "Count", "Empty", "Hello", "OnlyEn"], actual.Keys.Order()),
            () => Assert.Equal("Olá", actual["Hello"])
        );
    }

    [Fact]
    public void GetAllStrings_WhenSectionIsUnknown_ThenReturnsEmpty() {
        // arrange
        using var scope = new UICultureScope("pt-BR");
        var sut = _factory.Create("Unknown", "ignored");

        // act & assert
        Assert.Empty(sut.GetAllStrings(includeParentCultures: true));
    }

    [Fact]
    public void Create_WhenTypeAndBaseNameMapToSameSection_ThenReturnsSameInstance() {
        // act
        var byType = _factory.Create(typeof(Counter));
        var byName = _factory.Create(Section, "ignored");

        // assert
        Assert.Same(byType, byName);
    }

    [Fact]
    public void Create_WhenGenericType_ThenUsesClosedSectionName() {
        // arrange
        _provider.WithFile("loc/en-US.json", LocalizationFile.Of("Nameless.Web.Localization.Fixtures.Counter<string>", ("Hello", "Generic")));
        _provider.FireChange();
        _time.Advance(JsonLocalizationStore.DefaultReloadDelay);
        using var scope = new UICultureScope("en-US");

        // act & assert
        Assert.Equal("Generic", _factory.Create(typeof(Counter<string>))["Hello"].Value);
    }

    [Fact]
    public void Indexer_WhenStoreReloads_ThenSameLocalizerSeesNewValue() {
        // arrange
        using var scope = new UICultureScope("pt-BR");
        var sut = _factory.Create(typeof(Counter));
        _provider.WithFile("loc/pt-BR.json", LocalizationFile.Of(Section, ("Hello", "Oi")));

        // act
        _provider.FireChange();
        _time.Advance(JsonLocalizationStore.DefaultReloadDelay);

        // assert
        Assert.Equal("Oi", sut["Hello"].Value);
    }
}
