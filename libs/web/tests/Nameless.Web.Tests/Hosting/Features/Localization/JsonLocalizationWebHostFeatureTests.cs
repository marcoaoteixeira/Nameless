using System.Net.Http.Headers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Nameless.Hosting;
using Nameless.Web.Fakes;
using Nameless.Web.Localization;

namespace Nameless.Web.Hosting.Features.Localization;

public class JsonLocalizationWebHostFeatureTests {
    private const string Key = JsonLocalizationWebHostFeature.FileProviderServiceKey;
    private static readonly string Section = typeof(JsonLocalizationWebHostFeatureTests).FullName!;

    private static readonly HostFeatureContext Context = new([], NullLogger.Instance);

    private static InMemoryFileProvider Files() {
        return new InMemoryFileProvider()
               .WithFile("loc/en-US.json", LocalizationFile.Of(Section, ("Hello", "Hello")))
               .WithFile("loc/pt-BR.json", LocalizationFile.Of(Section, ("Hello", "Olá")));
    }

    private static WebApplicationBuilder CreateBuilder() {
        var builder = WebApplication.CreateSlimBuilder();

        builder.WebHost.UseTestServer();

        return builder;
    }

    private static string Lookup(IServiceProvider services) {
        using var scope = new UICultureScope("en-US");

        return services.GetRequiredService<IStringLocalizer<JsonLocalizationWebHostFeatureTests>>()["Hello"].Value;
    }

    [Fact]
    [UnitTest]
    public void Register_ThenResolvesJsonFactoryAndGenericLocalizer() {
        // arrange
        var builder = CreateBuilder();
        builder.Services.AddKeyedSingleton<IFileProvider>(Key, Files());

        // act
        new JsonLocalizationWebHostFeature().Register(builder, Context);
        using var services = builder.Services.BuildServiceProvider();

        // assert
        Assert.Multiple(
            () => Assert.IsType<JsonStringLocalizerFactory>(services.GetRequiredService<IStringLocalizerFactory>()),
            () => Assert.IsType<StringLocalizer<JsonLocalizationWebHostFeatureTests>>(services.GetRequiredService<IStringLocalizer<JsonLocalizationWebHostFeatureTests>>())
        );
    }

    [Fact]
    [UnitTest]
    public void Register_WhenAppDoesNotRegisterProvider_ThenDefaultIsContentRoot() {
        // arrange
        var builder = CreateBuilder();

        // act
        new JsonLocalizationWebHostFeature().Register(builder, Context);
        using var services = builder.Services.BuildServiceProvider();

        // assert
        Assert.Same(builder.Environment.ContentRootFileProvider, services.GetRequiredKeyedService<IFileProvider>(Key));
    }

    [Fact]
    [UnitTest]
    public void Register_WhenAppRegistersProviderBefore_ThenAppProviderIsUsed() {
        // arrange
        var builder = CreateBuilder();
        builder.Services.AddKeyedSingleton<IFileProvider>(Key, Files());

        // act
        new JsonLocalizationWebHostFeature().Register(builder, Context);
        using var services = builder.Services.BuildServiceProvider();

        // assert
        Assert.Equal("Hello", Lookup(services));
    }

    [Fact]
    [UnitTest]
    public void Register_WhenAppRegistersProviderAfter_ThenAppProviderIsUsed() {
        // arrange
        var builder = CreateBuilder();

        // act
        new JsonLocalizationWebHostFeature().Register(builder, Context);
        builder.Services.AddKeyedSingleton<IFileProvider>(Key, Files());
        using var services = builder.Services.BuildServiceProvider();

        // assert
        Assert.Equal("Hello", Lookup(services));
    }

    [Fact]
    [UnitTest]
    public void Register_ThenRequestLocalizationOptionsComeFromStartupCultures() {
        // arrange
        var builder = CreateBuilder();
        builder.Services.AddKeyedSingleton<IFileProvider>(Key, Files());

        // act
        new JsonLocalizationWebHostFeature().Register(builder, Context);
        using var services = builder.Services.BuildServiceProvider();
        var options = services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;

        // assert
        Assert.Multiple(
            () => Assert.Equal("en-US", options.DefaultRequestCulture.Culture.Name),
            () => Assert.Equal(["en-US", "pt-BR"], options.SupportedCultures!.Select(c => c.Name).Order()),
            () => Assert.Equal(["en-US", "pt-BR"], options.SupportedUICultures!.Select(c => c.Name).Order()),
            () => Assert.Equal(3, options.RequestCultureProviders.Count)
        );
    }

    [Fact]
    [UnitTest]
    public async Task Use_WhenDefaultCultureFileIsMissing_ThenThrows() {
        // arrange
        var builder = CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["JsonLocalization:DefaultCulture"] = "es" });
        builder.Services.AddKeyedSingleton<IFileProvider>(Key, Files());
        var sut = new JsonLocalizationWebHostFeature();
        sut.Register(builder, Context);
        await using var app = builder.Build();

        // act & assert
        Assert.Throws<InvalidOperationException>(() => sut.Use(app, Context));
    }

    [Fact]
    [UnitTest]
    public async Task Use_WhenOptionsAreInvalid_ThenThrows() {
        // arrange
        var builder = CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["JsonLocalization:FileDirectoryRelativePath"] = "../loc" });
        builder.Services.AddKeyedSingleton<IFileProvider>(Key, Files());
        var sut = new JsonLocalizationWebHostFeature();
        sut.Register(builder, Context);
        await using var app = builder.Build();

        // act & assert
        Assert.Throws<OptionsValidationException>(() => sut.Use(app, Context));
    }

    [Theory]
    [IntegrationTest]
    [InlineData("pt-BR", null, "Olá")]
    [InlineData("en-US", "c=pt-BR|uic=pt-BR", "Olá")]
    [InlineData("fr-FR", null, "Hello")]
    public async Task Request_ThenCultureIsResolvedFromRequest(string acceptLanguage, string? cookie, string expected) {
        // arrange
        var builder = CreateBuilder();
        builder.Services.AddKeyedSingleton<IFileProvider>(Key, Files());
        var sut = new JsonLocalizationWebHostFeature();
        sut.Register(builder, Context);
        await using var app = builder.Build();
        sut.Use(app, Context);
        app.MapGet("/", (IStringLocalizer<JsonLocalizationWebHostFeatureTests> localizer) => localizer["Hello"].Value);
        await app.StartAsync(TestContext.Current.CancellationToken);

        using var request = new HttpRequestMessage(HttpMethod.Get, "/");
        request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue(acceptLanguage));
        if (cookie is not null) {
            request.Headers.Add("Cookie", $"{CookieRequestCultureProvider.DefaultCookieName}={Uri.EscapeDataString(cookie)}");
        }

        // act
        using var response = await app.GetTestClient().SendAsync(request, TestContext.Current.CancellationToken);
        var actual = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        // assert
        Assert.Equal(expected, actual);
    }
}
