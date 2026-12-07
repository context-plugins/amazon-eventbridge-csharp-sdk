using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the API destination retrieved.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApiDestinationStateDescribeApiDestinationResponse>))]
public sealed class ApiDestinationStateDescribeApiDestinationResponse : OpenStringEnum<ApiDestinationStateDescribeApiDestinationResponse>
{
    private ApiDestinationStateDescribeApiDestinationResponse(string value) : base(value)
    {
    }

    public static readonly ApiDestinationStateDescribeApiDestinationResponse Active = new("ACTIVE");

    public static readonly ApiDestinationStateDescribeApiDestinationResponse Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
