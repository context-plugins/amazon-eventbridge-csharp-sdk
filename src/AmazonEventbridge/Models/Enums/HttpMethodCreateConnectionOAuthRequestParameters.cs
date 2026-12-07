using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The method to use for the authorization request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpMethodCreateConnectionOAuthRequestParameters>))]
public sealed class HttpMethodCreateConnectionOAuthRequestParameters : OpenStringEnum<HttpMethodCreateConnectionOAuthRequestParameters>
{
    private HttpMethodCreateConnectionOAuthRequestParameters(string value) : base(value)
    {
    }

    public static readonly HttpMethodCreateConnectionOAuthRequestParameters Get = new("GET");

    public static readonly HttpMethodCreateConnectionOAuthRequestParameters Post = new("POST");

    public static readonly HttpMethodCreateConnectionOAuthRequestParameters Put = new("PUT");

    public TResult Match<TResult>(Func<TResult> onGet,
        Func<TResult> onPost,
        Func<TResult> onPut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Get => onGet(),
            _ when this == Post => onPost(),
            _ when this == Put => onPut(),
            _ => otherwise(Value)
        };

    public void Match(Action onGet, Action onPost, Action onPut, Action<string> otherwise)
    {
        if (this == Get) onGet();
        else if (this == Post) onPost();
        else if (this == Put) onPut();
        else otherwise(Value);
    }
}
