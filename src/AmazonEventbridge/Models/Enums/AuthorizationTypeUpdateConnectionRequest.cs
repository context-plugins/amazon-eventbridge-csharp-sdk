using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The type of authorization to use for the connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizationTypeUpdateConnectionRequest>))]
public sealed class AuthorizationTypeUpdateConnectionRequest : OpenStringEnum<AuthorizationTypeUpdateConnectionRequest>
{
    private AuthorizationTypeUpdateConnectionRequest(string value) : base(value)
    {
    }

    public static readonly AuthorizationTypeUpdateConnectionRequest Basic = new("BASIC");

    public static readonly AuthorizationTypeUpdateConnectionRequest OauthClientCredentials = new(
        "OAUTH_CLIENT_CREDENTIALS");

    public static readonly AuthorizationTypeUpdateConnectionRequest ApiKey = new("API_KEY");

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
