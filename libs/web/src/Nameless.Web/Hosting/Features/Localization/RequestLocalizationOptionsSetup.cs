using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Options;
using Nameless.Web.Localization;

namespace Nameless.Web.Hosting.Features.Localization;

/// <summary>
///     Configures <see cref="RequestLocalizationOptions"/> from the cultures
///     loaded at startup and the default culture.
/// </summary>
internal sealed class RequestLocalizationOptionsSetup : IConfigureOptions<RequestLocalizationOptions> {
    private readonly JsonLocalizationStore _store;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RequestLocalizationOptionsSetup"/> class.
    /// </summary>
    /// <param name="store">The localization store.</param>
    public RequestLocalizationOptionsSetup(JsonLocalizationStore store) {
        _store = store;
    }

    /// <inheritdoc />
    public void Configure(RequestLocalizationOptions options) {
        options.DefaultRequestCulture = new RequestCulture(_store.DefaultCulture);
        options.SupportedCultures = [.. _store.StartupCultures];
        options.SupportedUICultures = [.. _store.StartupCultures];
    }
}
