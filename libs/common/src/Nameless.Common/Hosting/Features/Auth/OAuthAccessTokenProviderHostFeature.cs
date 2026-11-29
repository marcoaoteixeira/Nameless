using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Nameless.Auth;
using Nameless.Auth.OAuth;

namespace Nameless.Hosting.Features.Auth;

/// <summary>
///     OAuth Access Token Provider Host Feature
/// </summary>
public sealed class OAuthAccessTokenProviderHostFeature : AccessTokenProviderHostFeature<OAuthTokenRequest> {
    /// <inheritdoc />
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        base.Register(builder, context);

        builder.Services.RegisterOptionsWithValidation<
            OAuthClientOptions,
            OAuthClientOptionsValidation
        >(builder.Configuration);
    }

    /// <inheritdoc />
    protected override IAccessTokenProvider<OAuthTokenRequest> CreateAccessTokenProvider(IServiceProvider provider, string httpClientName) {
        return new OAuthAccessTokenProvider(
            httpClientFactory: provider.GetRequiredService<IHttpClientFactory>(),
            httpClientName,
            timeProvider: provider.GetService<TimeProvider>() ?? TimeProvider.System,
            options: provider.GetOptions<OAuthClientOptions>()
        );
    }
}
