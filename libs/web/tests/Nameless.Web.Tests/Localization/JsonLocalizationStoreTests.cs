using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Nameless.Web.Fakes;

namespace Nameless.Web.Localization;

[UnitTest]
public class JsonLocalizationStoreTests {
    private const string Section = "S";

    private readonly FakeTimeProvider _time = new();
    private readonly ListLogger<JsonLocalizationStore> _logger = new();

    private JsonLocalizationStore CreateStore(InMemoryFileProvider provider, JsonLocalizationOptions? options = null) {
        return new JsonLocalizationStore(
            provider,
            Options.Create(options ?? new JsonLocalizationOptions()),
            _time,
            _logger,
            JsonLocalizationStore.DefaultReloadDelay
        );
    }

    private static InMemoryFileProvider Files() {
        return new InMemoryFileProvider()
               .WithFile("loc/en-US.json", LocalizationFile.Of(Section, ("Hello", "Hello")))
               .WithFile("loc/pt.json", LocalizationFile.Of(Section, ("Hello", "Olá")))
               .WithFile("loc/pt-BR.json", LocalizationFile.Of(Section, ("Hello", "Olá BR")));
    }

    private static string? Text(JsonLocalizationStore store, string culture, string key = "Hello") {
        return store.GetSection(culture, Section)?.GetValueOrDefault(key);
    }

    private void FireAndReload(InMemoryFileProvider provider) {
        provider.FireChange();
        _time.Advance(JsonLocalizationStore.DefaultReloadDelay);
    }

    // ---- Initial load ----

    [Fact]
    public void Load_WhenCultureFiles_ThenAllCulturesAreAvailable() {
        // act
        using var store = CreateStore(Files());

        // assert
        Assert.Multiple(
            () => Assert.Equal("Hello", Text(store, "en-US")),
            () => Assert.Equal("Olá", Text(store, "pt")),
            () => Assert.Equal("Olá BR", Text(store, "pt-BR")),
            () => Assert.Equal(["en-US", "pt", "pt-BR"], store.StartupCultures.Select(c => c.Name).Order()),
            () => Assert.Equal("en-US", store.DefaultCulture.Name)
        );
    }

    [Fact]
    public void Load_WhenNonJsonFilesOrUpperCaseExtension_ThenIgnoresOrAcceptsThem() {
        // arrange
        var provider = Files().WithFile("loc/readme.txt", "not json")
                              .WithFile("loc/.gitkeep", string.Empty)
                              .WithFile("loc/es.JSON", LocalizationFile.Of(Section, ("Hello", "Hola")));

        // act
        using var store = CreateStore(provider);

        // assert
        Assert.Equal("Hola", Text(store, "es"));
    }

    [Fact]
    public void Load_WhenFileNameIsLowerCaseCulture_ThenNormalizesCultureName() {
        // arrange
        var provider = new InMemoryFileProvider().WithFile("loc/en-us.json", LocalizationFile.Of(Section, ("Hello", "Hello")));

        // act
        using var store = CreateStore(provider);

        // assert
        Assert.Equal("Hello", Text(store, "en-US"));
    }

    [Theory]
    [InlineData("foo.json")]
    [InlineData("neutral.json")]
    [InlineData("xx-YY.json")]
    [InlineData(".json")]
    public void Load_WhenFileNameIsNotCulture_ThenThrowsNamingTheFile(string fileName) {
        // arrange
        var provider = Files().WithFile($"loc/{fileName}", "{}");

        // act
        var exception = Assert.Throws<InvalidOperationException>(() => CreateStore(provider));

        // assert
        Assert.Contains(fileName, exception.Message);
    }

    [Fact]
    public void Load_WhenTwoFilesMapToSameCulture_ThenThrows() {
        // arrange
        var provider = Files().WithFile("loc/pt-br.json", "{}");

        // act & assert
        Assert.Throws<InvalidOperationException>(() => CreateStore(provider));
    }

    [Fact]
    public void Load_WhenDirectoryIsMissing_ThenThrows() {
        // act & assert
        Assert.Throws<InvalidOperationException>(() => CreateStore(new InMemoryFileProvider()));
    }

    [Fact]
    public void Load_WhenDefaultCultureFileIsMissing_ThenThrows() {
        // arrange
        var options = new JsonLocalizationOptions { DefaultCulture = "es" };

        // act
        var exception = Assert.Throws<InvalidOperationException>(() => CreateStore(Files(), options));

        // assert
        Assert.Contains("es", exception.Message);
    }

    [Fact]
    public void Load_WhenFileIsMalformed_ThenThrowsNamingTheFile() {
        // arrange
        var provider = Files().WithFile("loc/pt.json", "{ broken");

        // act
        var exception = Assert.Throws<InvalidDataException>(() => CreateStore(provider));

        // assert
        Assert.Contains("pt.json", exception.Message);
    }

    [Fact]
    public void Load_WhenFileIsUnreadable_ThenThrowsNamingTheFile() {
        // arrange
        var provider = Files().WithUnreadableFile("loc/pt.json");

        // act
        var exception = Assert.Throws<InvalidOperationException>(() => CreateStore(provider));

        // assert
        Assert.Contains("pt.json", exception.Message);
    }

    [Fact]
    public void Load_WhenItFails_ThenStopsWatching() {
        // arrange
        var provider = Files().WithFile("loc/pt.json", "{ broken");
        Assert.Throws<InvalidDataException>(() => CreateStore(provider));
        var reads = provider.DirectoryReadCount;

        // act
        FireAndReload(provider);

        // assert
        Assert.Equal(reads, provider.DirectoryReadCount);
    }

    [Fact]
    public void Load_WhenDirectoryHasSurroundingSlashes_ThenTrimsThem() {
        // arrange
        var options = new JsonLocalizationOptions { FileDirectoryRelativePath = "loc/" };

        // act
        using var store = CreateStore(Files(), options);

        // assert
        Assert.Equal("Hello", Text(store, "en-US"));
    }

    [Fact]
    public void Load_WhenAutoReloadIsFalse_ThenNeverWatches() {
        // arrange
        var provider = Files();

        // act
        using var store = CreateStore(provider, new JsonLocalizationOptions { AutoReload = false });

        // assert
        Assert.Equal(0, provider.WatchCount);
    }

    [Fact]
    public void Load_WhenProviderCannotWatch_ThenLogsInformation() {
        // arrange
        var provider = Files();
        provider.SupportsWatch = false;

        // act
        using var store = CreateStore(provider);

        // assert
        Assert.Equal(1, _logger.Count(LogLevel.Information));
    }

    // ---- Reload ----

    [Fact]
    public void Reload_WhenDelayHasNotElapsed_ThenKeepsContent() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.WithFile("loc/pt.json", LocalizationFile.Of(Section, ("Hello", "Oi")));

        // act
        provider.FireChange();
        _time.Advance(JsonLocalizationStore.DefaultReloadDelay - TimeSpan.FromMilliseconds(1));

        // assert
        Assert.Equal("Olá", Text(store, "pt"));
    }

    [Fact]
    public void Reload_WhenDelayElapses_ThenPublishesNewContent() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.WithFile("loc/pt.json", LocalizationFile.Of(Section, ("Hello", "Oi")));

        // act
        FireAndReload(provider);

        // assert
        Assert.Equal("Oi", Text(store, "pt"));
    }

    [Fact]
    public void Reload_WhenChangesBurst_ThenReloadsOnce() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        var reads = provider.DirectoryReadCount;

        // act
        provider.FireChange();
        provider.FireChange();
        provider.FireChange();
        _time.Advance(JsonLocalizationStore.DefaultReloadDelay);

        // assert
        Assert.Equal(reads + 1, provider.DirectoryReadCount);
    }

    [Fact]
    public void Reload_WhenFileIsMalformed_ThenKeepsItsLastGoodContentAndUpdatesOthers() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.WithFile("loc/pt.json", "{ broken")
                .WithFile("loc/en-US.json", LocalizationFile.Of(Section, ("Hello", "Hi")));

        // act
        FireAndReload(provider);

        // assert
        Assert.Multiple(
            () => Assert.Equal("Olá", Text(store, "pt")),
            () => Assert.Equal("Hi", Text(store, "en-US")),
            () => Assert.Single(_logger.Entries, entry => entry.Level == LogLevel.Error && entry.Message.Contains("pt.json"))
        );
    }

    [Fact]
    public void Reload_WhenFileIsUnreadable_ThenKeepsItsLastGoodContent() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.WithUnreadableFile("loc/pt.json");

        // act
        FireAndReload(provider);

        // assert
        Assert.Multiple(
            () => Assert.Equal("Olá", Text(store, "pt")),
            () => Assert.Equal(1, _logger.Count(LogLevel.Error))
        );
    }

    [Fact]
    public void Reload_WhenBadFileIsFixed_ThenRecovers() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.WithFile("loc/pt.json", "{ broken");
        FireAndReload(provider);
        provider.WithFile("loc/pt.json", LocalizationFile.Of(Section, ("Hello", "Oi")));

        // act
        FireAndReload(provider);

        // assert
        Assert.Equal("Oi", Text(store, "pt"));
    }

    [Fact]
    public void Reload_WhenKeyIsRemoved_ThenKeyDisappearsFromCulture() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.WithFile("loc/pt.json", LocalizationFile.Of(Section, ("Other", "Outro")));

        // act
        FireAndReload(provider);

        // assert
        Assert.Null(Text(store, "pt"));
    }

    [Fact]
    public void Reload_WhenFileIsDeleted_ThenCultureIsDropped() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.Remove("loc/pt.json");

        // act
        FireAndReload(provider);

        // assert
        Assert.Null(store.GetSection("pt", Section));
    }

    [Fact]
    public void Reload_WhenDefaultCultureFileIsDeleted_ThenKeepsItAndLogsError() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.Remove("loc/en-US.json");

        // act
        FireAndReload(provider);

        // assert
        Assert.Multiple(
            () => Assert.Equal("Hello", Text(store, "en-US")),
            () => Assert.Equal(1, _logger.Count(LogLevel.Error))
        );
    }

    [Fact]
    public void Reload_WhenFileIsAdded_ThenCultureIsAvailableButNotInStartupCultures() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.WithFile("loc/es.json", LocalizationFile.Of(Section, ("Hello", "Hola")));

        // act
        FireAndReload(provider);

        // assert
        Assert.Multiple(
            () => Assert.Equal("Hola", Text(store, "es")),
            () => Assert.DoesNotContain(store.StartupCultures, culture => culture.Name == "es")
        );
    }

    [Fact]
    public void Reload_WhenUnexpectedErrorOccurs_ThenKeepsContentAndLogsError() {
        // arrange
        var provider = Files();
        using var store = CreateStore(provider);
        provider.DirectoryException = new UnauthorizedAccessException("denied");

        // act
        var exception = Record.Exception(() => FireAndReload(provider));

        // assert
        Assert.Multiple(
            () => Assert.Null(exception),
            () => Assert.Equal("Olá", Text(store, "pt")),
            () => Assert.Equal(1, _logger.Count(LogLevel.Error))
        );
    }

    [Fact]
    public void Dispose_WhenChangeFiresAfterwards_ThenDoesNotReload() {
        // arrange
        var provider = Files();
        var store = CreateStore(provider);
        var reads = provider.DirectoryReadCount;

        // act
        store.Dispose();
        store.Dispose();
        FireAndReload(provider);

        // assert
        Assert.Equal(reads, provider.DirectoryReadCount);
    }
}
