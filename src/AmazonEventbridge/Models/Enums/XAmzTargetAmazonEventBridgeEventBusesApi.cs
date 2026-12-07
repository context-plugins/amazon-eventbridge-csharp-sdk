using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeEventBusesApi>))]
public sealed class XAmzTargetAmazonEventBridgeEventBusesApi : OpenStringEnum<XAmzTargetAmazonEventBridgeEventBusesApi>
{
    private XAmzTargetAmazonEventBridgeEventBusesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeEventBusesApi AwsEventsListEventBuses = new(
        "AWSEvents.ListEventBuses");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListEventBuses, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListEventBuses => onAwsEventsListEventBuses(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListEventBuses, Action<string> otherwise)
    {
        if (this == AwsEventsListEventBuses) onAwsEventsListEventBuses();
        else otherwise(Value);
    }
}
