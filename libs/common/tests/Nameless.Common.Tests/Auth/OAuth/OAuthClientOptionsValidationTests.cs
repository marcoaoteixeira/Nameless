using Microsoft.Extensions.Options;

namespace Nameless.Auth.OAuth;

[UnitTest]
public class OAuthClientOptionsValidationTests {
    private static OAuthClientOptions CreateValidOptions(Action<OAuthClientOptions>? tweak = null) {
        var options = new OAuthClientOptions {
            TokenEndpoint = new Uri("https://idp.example.com/oauth/token"),
            ClientId = "my-client",
            ClientSecret = "my-secret"
        };
        tweak?.Invoke(options);
        return options;
    }

    private static ValidateOptionsResult Validate(OAuthClientOptions options) {
        return new OAuthClientOptionsValidation().Validate(name: null, options);
    }

    [Fact]
    public void Valid_options_succeed() {
        // act
        var result = Validate(CreateValidOptions());

        // assert
        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Missing_token_endpoint_is_rejected() {
        // act
        var result = Validate(CreateValidOptions(o => o.TokenEndpoint = null!));

        // assert
        Assert.True(result.Failed);
        Assert.Contains(nameof(OAuthClientOptions.TokenEndpoint), result.FailureMessage);
    }

    [Fact]
    public void Relative_token_endpoint_is_rejected() {
        // act
        var result = Validate(CreateValidOptions(o => o.TokenEndpoint = new Uri("/oauth/token", UriKind.Relative)));

        // assert
        Assert.True(result.Failed);
        Assert.Contains(nameof(OAuthClientOptions.TokenEndpoint), result.FailureMessage);
    }

    [Fact]
    public void Plain_http_is_rejected_for_remote_hosts() {
        // act
        var result = Validate(CreateValidOptions(o => o.TokenEndpoint = new Uri("http://idp.example.com/t")));

        // assert
        Assert.True(result.Failed);
        Assert.Contains("HTTPS", result.FailureMessage);
    }

    [Fact]
    public void Plain_http_is_allowed_for_loopback() {
        // act
        var result = Validate(CreateValidOptions(o => o.TokenEndpoint = new Uri("http://localhost:5000/t")));

        // assert
        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Missing_client_id_is_rejected(string? clientId) {
        // act
        var result = Validate(CreateValidOptions(o => o.ClientId = clientId!));

        // assert
        Assert.True(result.Failed);
        Assert.Contains(nameof(OAuthClientOptions.ClientId), result.FailureMessage);
    }

    [Theory]
    [InlineData(ClientAuthenticationType.ClientSecretBasic)]
    [InlineData(ClientAuthenticationType.ClientSecretPost)]
    public void Client_secret_is_required_unless_the_client_is_public(ClientAuthenticationType authentication) {
        // act
        var result = Validate(CreateValidOptions(o => {
            o.ClientSecret = null;
            o.ClientAuthentication = authentication;
        }));

        // assert
        Assert.True(result.Failed);
        Assert.Contains(nameof(OAuthClientOptions.ClientSecret), result.FailureMessage);
    }

    [Fact]
    public void Public_client_does_not_require_a_client_secret() {
        // act
        var result = Validate(CreateValidOptions(o => {
            o.ClientSecret = null;
            o.ClientAuthentication = ClientAuthenticationType.None;
        }));

        // assert
        Assert.True(result.Succeeded);
    }
}
