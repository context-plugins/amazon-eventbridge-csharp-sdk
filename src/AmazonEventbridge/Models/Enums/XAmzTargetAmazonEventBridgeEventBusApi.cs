using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeEventBusApi>))]
public sealed class XAmzTargetAmazonEventBridgeEventBusApi : OpenStringEnum<XAmzTargetAmazonEventBridgeEventBusApi>
{
    private XAmzTargetAmazonEventBridgeEventBusApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeEventBusApi AwsEventsCreateEventBus = new(
        "AWSEvents.CreateEventBus");

    public TResult Match<TResult>(Func<TResult> onAwsEventsCreateEventBus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsCreateEventBus => onAwsEventsCreateEventBus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsCreateEventBus, Action<string> otherwise)
    {
        if (this == AwsEventsCreateEventBus) onAwsEventsCreateEventBus();
        else otherwise(Value);
    }
}
