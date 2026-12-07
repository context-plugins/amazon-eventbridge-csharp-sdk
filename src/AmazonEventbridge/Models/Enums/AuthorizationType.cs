using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The authorization type specified for the connection. OAUTH tokens are refreshed when a 401 or 407 response is returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizationType>))]
public sealed class AuthorizationType : OpenStringEnum<AuthorizationType>
{
    private AuthorizationType(string value) : base(value)
    {
    }

    public static readonly AuthorizationType Basic = new("BASIC");

    public static readonly AuthorizationType OauthClientCredentials = new("OAUTH_CLIENT_CREDENTIALS");

    public static readonly AuthorizationType ApiKey = new("API_KEY");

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
