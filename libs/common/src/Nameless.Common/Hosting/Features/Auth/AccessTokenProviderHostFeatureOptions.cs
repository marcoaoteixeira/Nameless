using Microsoft.Extensions.DependencyInjection;
using Nameless.Auth;
using Nameless.Contracts;

namespace Nameless.Hosting.Features.Auth;

/// <summary>
///     Access Token Provider Feature Options
/// </summary>
/// <typeparam name="TRequest">
///     Type of the request.
/// </typeparam>
public class AccessTokenProviderHostFeatureOptions<TRequest> where TRequest : notnull {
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
    public IEqualityComparer<TRequest>? RequestComparer { get; private set; }

    /// <summary>
    ///     Gets the delegate that configures the HTTP client for the
    ///     <see cref="IAccessTokenProvider{TRequest}"/>.
    /// </summary>
    public Action<IHttpClientBuilder>? ConfigureHttpClient { get; private set; }

    /// <summary>
    ///     Sets whether it should use caching to store for a while the token
    ///     before require it again.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of <see cref="AccessTokenProviderHostFeatureOptions{TRequest}"/>
    ///     so other actions can be chained.
    /// </returns>
    public AccessTokenProviderHostFeatureOptions<TRequest> WithUseCache(bool value) {
        UseCache = value;

        return this;
    }

    /// <summary>
    ///     Sets cache expiration time.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of <see cref="AccessTokenProviderHostFeatureOptions{TRequest}"/>
    ///     so other actions can be chained.
    /// </returns>
    public AccessTokenProviderHostFeatureOptions<TRequest> WithClockSkew(TimeSpan value) {
        ClockSkew = Throws.When.LowerThan(
            value,
            TimeSpan.Zero,
            paramName: nameof(ClockSkew)
        );

        return this;
    }

    /// <summary>
    ///     Sets the request object equality comparer.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of <see cref="AccessTokenProviderHostFeatureOptions{TRequest}"/>
    ///     so other actions can be chained.
    /// </returns>
    public AccessTokenProviderHostFeatureOptions<TRequest> WithRequestComparer(IEqualityComparer<TRequest> value) {
        RequestComparer = Throws.When.Null(value);

        return this;
    }

    /// <summary>
    ///     Sets the delegate that configures the HTTP client for the
    ///     <see cref="IAccessTokenProvider{TRequest}"/>.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of <see cref="AccessTokenProviderHostFeatureOptions{TRequest}"/>
    ///     so other actions can be chained.
    /// </returns>
    public AccessTokenProviderHostFeatureOptions<TRequest> WithHttpClientConfiguration(Action<IHttpClientBuilder> value) {
        ConfigureHttpClient += Throws.When.Null(value);

        return this;
    }
}


/// <summary>
///     Access Token Provider Options
/// </summary>
public class AccessTokenProviderOptions<TRequest> where TRequest : notnull {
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
    public IEqualityComparer<TRequest>? RequestComparer { get; private set; }

    /// <summary>
    ///     Gets the delegate that configures the HTTP client for the
    ///     <see cref="IAccessTokenProvider{TRequest}"/>.
    /// </summary>
    public Action<IHttpClientBuilder>? ConfigureHttpClient { get; private set; }

    /// <summary>
    ///     Sets whether it should use caching to store for a while the token
    ///     before require it again.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of <see cref="AccessTokenProviderOptions{TRequest}"/>
    ///     so other actions can be chained.
    /// </returns>
    public AccessTokenProviderOptions<TRequest> WithUseCache(bool value) {
        UseCache = value;

        return this;
    }

    /// <summary>
    ///     Sets cache expiration time.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of <see cref="AccessTokenProviderOptions{TRequest}"/>
    ///     so other actions can be chained.
    /// </returns>
    public AccessTokenProviderOptions<TRequest> WithClockSkew(TimeSpan value) {
        ClockSkew = Throws.When.LowerThan(
            value,
            TimeSpan.Zero,
            paramName: nameof(ClockSkew)
        );

        return this;
    }

    /// <summary>
    ///     Sets the request object equality comparer.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of <see cref="AccessTokenProviderOptions{TRequest}"/>
    ///     so other actions can be chained.
    /// </returns>
    public AccessTokenProviderOptions<TRequest> WithRequestComparer(IEqualityComparer<TRequest> value) {
        RequestComparer = Throws.When.Null(value);

        return this;
    }

    /// <summary>
    ///     Sets the delegate that configures the HTTP client for the
    ///     <see cref="IAccessTokenProvider{TRequest}"/>.
    /// </summary>
    /// <param name="value">
    ///     The value.
    /// </param>
    /// <returns>
    ///     The current instance of <see cref="AccessTokenProviderOptions{TRequest}"/>
    ///     so other actions can be chained.
    /// </returns>
    public AccessTokenProviderOptions<TRequest> WithHttpClientConfiguration(Action<IHttpClientBuilder> value) {
        ConfigureHttpClient += Throws.When.Null(value);

        return this;
    }
}