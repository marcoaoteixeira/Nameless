using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Nameless.Auth;
using Nameless.Auth.OAuth;
using Nameless.Configuration;
using Nameless.Helpers;

namespace Nameless.Hosting.Features.Auth;

/// <summary>
///     OAuth Access Token Provider Host Feature
/// </summary>
public sealed class OAuthAccessTokenProviderHostFeature : HostFeature<OAuthAccessTokenProviderHostFeatureOptions> {
    /// <inheritdoc />
    public override void Register(IHostApplicationBuilder builder, HostFeatureContext context) {
        var options = ActionHelper.FromDelegate(ConfigureFeature);

        builder.Services.RegisterConfigurationOptions<OAuthClientOptions, OAuthClientOptionsValidation>(
            builder.Configuration
        );

        const string HttpClientName = $"token-source:{nameof(OAuthTokenRequest)}";

        builder.Services.TryAddSingleton(TimeProvider.System);

        builder.Services.TryAddSingleton<IAccessTokenProvider<OAuthTokenRequest>>(provider => {
            var timeProvider = provider.GetRequiredService<TimeProvider>();
            var tokenProvider = new OAuthAccessTokenProvider(
                httpClientFactory: provider.GetRequiredService<IHttpClientFactory>(),
                HttpClientName,
                timeProvider,
                provider.GetRequiredService<IOptions<OAuthClientOptions>>()
            );

            return options.UseCache
                ? new CachingAccessTokenProvider<OAuthTokenRequest>(tokenProvider, timeProvider, options.ClockSkew, options.RequestComparer)
                : tokenProvider;
        });

        var httpClientBuilder = builder.Services.AddHttpClient(HttpClientName);

        options.ConfigureHttpClient?.Invoke(
            httpClientBuilder
        );
    }
}
