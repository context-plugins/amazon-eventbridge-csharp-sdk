using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The method to use for the API destination.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpMethodUpdateApiDestinationRequest>))]
public sealed class HttpMethodUpdateApiDestinationRequest : OpenStringEnum<HttpMethodUpdateApiDestinationRequest>
{
    private HttpMethodUpdateApiDestinationRequest(string value) : base(value)
    {
    }

    public static readonly HttpMethodUpdateApiDestinationRequest Post = new("POST");

    public static readonly HttpMethodUpdateApiDestinationRequest Get = new("GET");

    public static readonly HttpMethodUpdateApiDestinationRequest Head = new("HEAD");

    public static readonly HttpMethodUpdateApiDestinationRequest Options = new("OPTIONS");

    public static readonly HttpMethodUpdateApiDestinationRequest Put = new("PUT");

    public static readonly HttpMethodUpdateApiDestinationRequest Patch = new("PATCH");

    public static readonly HttpMethodUpdateApiDestinationRequest Delete = new("DELETE");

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
