using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The method to use for the request to the HTTP invocation endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpMethodCreateApiDestinationRequest>))]
public sealed class HttpMethodCreateApiDestinationRequest : OpenStringEnum<HttpMethodCreateApiDestinationRequest>
{
    private HttpMethodCreateApiDestinationRequest(string value) : base(value)
    {
    }

    public static readonly HttpMethodCreateApiDestinationRequest Post = new("POST");

    public static readonly HttpMethodCreateApiDestinationRequest Get = new("GET");

    public static readonly HttpMethodCreateApiDestinationRequest Head = new("HEAD");

    public static readonly HttpMethodCreateApiDestinationRequest Options = new("OPTIONS");

    public static readonly HttpMethodCreateApiDestinationRequest Put = new("PUT");

    public static readonly HttpMethodCreateApiDestinationRequest Patch = new("PATCH");

    public static readonly HttpMethodCreateApiDestinationRequest Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onPost,
        Func<TResult> onGet,
        Func<TResult> onHead,
        Func<TResult> onOptions,
        Func<TResult> onPut,
        Func<TResult> onPatch,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Post => onPost(),
            _ when this == Get => onGet(),
            _ when this == Head => onHead(),
            _ when this == Options => onOptions(),
            _ when this == Put => onPut(),
            _ when this == Patch => onPatch(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onPost,
        Action onGet,
        Action onHead,
        Action onOptions,
        Action onPut,
        Action onPatch,
        Action onDelete,
        Action<string> otherwise)
    {
        if (this == Post) onPost();
        else if (this == Get) onGet();
        else if (this == Head) onHead();
        else if (this == Options) onOptions();
        else if (this == Put) onPut();
        else if (this == Patch) onPatch();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
