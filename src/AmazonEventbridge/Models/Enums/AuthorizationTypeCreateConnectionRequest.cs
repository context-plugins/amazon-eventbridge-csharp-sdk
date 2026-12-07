using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The type of authorization to use for the connection. OAUTH tokens are refreshed when a 401 or 407 response is returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizationTypeCreateConnectionRequest>))]
public sealed class AuthorizationTypeCreateConnectionRequest : OpenStringEnum<AuthorizationTypeCreateConnectionRequest>
{
    private AuthorizationTypeCreateConnectionRequest(string value) : base(value)
    {
    }

    public static readonly AuthorizationTypeCreateConnectionRequest Basic = new("BASIC");

    public static readonly AuthorizationTypeCreateConnectionRequest OauthClientCredentials = new(
        "OAUTH_CLIENT_CREDENTIALS");

    public static readonly AuthorizationTypeCreateConnectionRequest ApiKey = new("API_KEY");

    public TResult Match<TResult>(Func<TResult> onBasic,
        Func<TResult> onOauthClientCredentials,
        Func<TResult> onApiKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == OauthClientCredentials => onOauthClientCredentials(),
            _ when this == ApiKey => onApiKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onOauthClientCredentials, Action onApiKey, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == OauthClientCredentials) onOauthClientCredentials();
        else if (this == ApiKey) onApiKey();
        else otherwise(Value);
    }
}
