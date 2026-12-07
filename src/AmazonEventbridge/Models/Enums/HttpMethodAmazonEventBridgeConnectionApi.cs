using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The method used to connect to the HTTP endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpMethodAmazonEventBridgeConnectionApi>))]
public sealed class HttpMethodAmazonEventBridgeConnectionApi : OpenStringEnum<HttpMethodAmazonEventBridgeConnectionApi>
{
    private HttpMethodAmazonEventBridgeConnectionApi(string value) : base(value)
    {
    }

    public static readonly HttpMethodAmazonEventBridgeConnectionApi Get = new("GET");

    public static readonly HttpMethodAmazonEventBridgeConnectionApi Post = new("POST");

    public static readonly HttpMethodAmazonEventBridgeConnectionApi Put = new("PUT");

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
