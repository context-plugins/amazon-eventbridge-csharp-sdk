using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of event replication.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEventBridgeEndpointApi>))]
public sealed class StateAmazonEventBridgeEndpointApi : OpenStringEnum<StateAmazonEventBridgeEndpointApi>
{
    private StateAmazonEventBridgeEndpointApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEventBridgeEndpointApi Enabled = new("ENABLED");

    public static readonly StateAmazonEventBridgeEndpointApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
