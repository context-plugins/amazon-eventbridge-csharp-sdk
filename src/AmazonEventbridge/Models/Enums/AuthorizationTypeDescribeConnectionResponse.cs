using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The type of authorization specified for the connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizationTypeDescribeConnectionResponse>))]
public sealed class AuthorizationTypeDescribeConnectionResponse : OpenStringEnum<AuthorizationTypeDescribeConnectionResponse>
{
    private AuthorizationTypeDescribeConnectionResponse(string value) : base(value)
    {
    }

    public static readonly AuthorizationTypeDescribeConnectionResponse Basic = new("BASIC");

    public static readonly AuthorizationTypeDescribeConnectionResponse OauthClientCredentials = new(
        "OAUTH_CLIENT_CREDENTIALS");

    public static readonly AuthorizationTypeDescribeConnectionResponse ApiKey = new("API_KEY");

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
