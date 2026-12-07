using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the API destination that was updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApiDestinationStateUpdateApiDestinationResponse>))]
public sealed class ApiDestinationStateUpdateApiDestinationResponse : OpenStringEnum<ApiDestinationStateUpdateApiDestinationResponse>
{
    private ApiDestinationStateUpdateApiDestinationResponse(string value) : base(value)
    {
    }

    public static readonly ApiDestinationStateUpdateApiDestinationResponse Active = new("ACTIVE");

    public static readonly ApiDestinationStateUpdateApiDestinationResponse Inactive = new("INACTIVE");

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
