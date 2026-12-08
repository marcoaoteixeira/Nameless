using Nameless.Configuration;

namespace Nameless.Auth.OAuth;

/// <summary>
///     Stable configuration of the OAuth client. Anything that varies between
///     requests (grant, scope, code, ...) goes in
///     <see cref="OAuthTokenRequest"/>.
/// </summary>
[ConfigurationSectionKey(SectionKey, UseChildren = true)]
public sealed class OAuthClientOptions {
    /// <summary>
    ///     The section key for this option.
    /// </summary>
    public const string SectionKey = "OAuth:Client";

    /// <summary>
    ///     URL of the Token Endpoint. Must be HTTPS, except for loopback addresses.
    /// </summary>
    public Uri TokenEndpoint { get; set; } = null!;

    /// <summary>
    ///     Client identifier.
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    ///     Client secret. Required unless <see cref="ClientAuthentication"/>
    ///     is <see cref="ClientAuthenticationType.None"/>.
    /// </summary>
    public string? ClientSecret { get; set; }

    /// <summary>
    ///     Client authentication method. Defaults to
    ///     <see cref="ClientAuthenticationType.ClientSecretBasic"/>.
    /// </summary>
    public ClientAuthenticationType ClientAuthentication { get; set; } = ClientAuthenticationType.ClientSecretBasic;
}