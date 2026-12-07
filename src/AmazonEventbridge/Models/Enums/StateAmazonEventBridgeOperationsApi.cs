using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the event source. If it is ACTIVE, you have already created a matching event bus for this event source, and that event bus is active. If it is PENDING, either you haven't yet created a matching event bus, or that event bus is deactivated. If it is DELETED, you have created a matching event bus, but the event source has since been deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEventBridgeOperationsApi>))]
public sealed class StateAmazonEventBridgeOperationsApi : OpenStringEnum<StateAmazonEventBridgeOperationsApi>
{
    private StateAmazonEventBridgeOperationsApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEventBridgeOperationsApi Pending = new("PENDING");

    public static readonly StateAmazonEventBridgeOperationsApi Active = new("ACTIVE");

    public static readonly StateAmazonEventBridgeOperationsApi Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onActive, Action onDeleted, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
