using Microsoft.Extensions.DependencyInjection;
using Nameless.Auth.OAuth;
using Nameless.Contracts;

namespace Nameless.Hosting.Features.Auth;

/// <summary>
///     OAuth Access Token Provider Host Feature Options
/// </summary>
public class OAuthAccessTokenProviderHostFeatureOptions {
    /// <summary>
    ///     Whether it should use caching to store for a while the token
    ///     before require it again. Default is <c>true</c>.
    /// </summary>
    public bool UseCache { get; private set; } = true;

    /// <summary>
    ///     Margin before expiration at which the cache renews the token. Defaults
    ///     to 60 s.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     The value is negative.
    /// </exception>
    public TimeSpan ClockSkew { get; private set; } = TimeSpan.FromSeconds(60);

    /// <summary>
    ///     Gets the request comparer.
    /// </summary>
    public IEqualityComparer<OAuthTokenRequest>? RequestComparer { get; private set; }

    /// <summary>
    ///     Gets the delegate that configures the HTTP client for the
    ///     <see cref="OAuthAccessTokenProvider"/>.
    /// </summary>
    public Action<IHttpClientBuilder>? ConfigureHttpClient { get; private set; }

    /// <summary>
    ///     Whether it should use caching to store for a while the token before
    ///     require it again.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of
    ///     <see cref="OAuthAccessTokenProviderHostFeatureOptions"/> so other
    ///     actions can be chained.
    /// </returns>
    public OAuthAccessTokenProviderHostFeatureOptions WithUseCache(bool value) {
        UseCache = value;

        return this;
    }

    /// <summary>
    ///     Margin before expiration at which the cache renews the token.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of
    ///     <see cref="OAuthAccessTokenProviderHostFeatureOptions"/> so other
    ///     actions can be chained.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     The value is negative.
    /// </exception>
    public OAuthAccessTokenProviderHostFeatureOptions WithClockSkew(TimeSpan value) {
        ClockSkew = Throws.When.LowerThan(value, compare: TimeSpan.Zero);

        return this;
    }

    /// <summary>
    ///     Defines the request comparer for the cache.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of
    ///     <see cref="OAuthAccessTokenProviderHostFeatureOptions"/> so other
    ///     actions can be chained.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///     if <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public OAuthAccessTokenProviderHostFeatureOptions WithRequestComparer(IEqualityComparer<OAuthTokenRequest> value) {
        RequestComparer = Throws.When.Null(value);

        return this;
    }

    /// <summary>
    ///     Defines the HTTP client configuration delegate for the request.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of
    ///     <see cref="OAuthAccessTokenProviderHostFeatureOptions"/> so other
    ///     actions can be chained.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///     if <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public OAuthAccessTokenProviderHostFeatureOptions WithConfigureHttpClient(Action<IHttpClientBuilder> value) {
        ConfigureHttpClient = Throws.When.Null(value);

        return this;
    }
}