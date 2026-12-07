using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the API destination that was created by the request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApiDestinationStateCreateApiDestinationResponse>))]
public sealed class ApiDestinationStateCreateApiDestinationResponse : OpenStringEnum<ApiDestinationStateCreateApiDestinationResponse>
{
    private ApiDestinationStateCreateApiDestinationResponse(string value) : base(value)
    {
    }

    public static readonly ApiDestinationStateCreateApiDestinationResponse Active = new("ACTIVE");

    public static readonly ApiDestinationStateCreateApiDestinationResponse Inactive = new("INACTIVE");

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
