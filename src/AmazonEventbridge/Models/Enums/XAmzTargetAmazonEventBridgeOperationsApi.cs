using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeOperationsApi>))]
public sealed class XAmzTargetAmazonEventBridgeOperationsApi : OpenStringEnum<XAmzTargetAmazonEventBridgeOperationsApi>
{
    private XAmzTargetAmazonEventBridgeOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeOperationsApi AwsEventsActivateEventSource = new(
        "AWSEvents.ActivateEventSource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsActivateEventSource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsActivateEventSource => onAwsEventsActivateEventSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsActivateEventSource, Action<string> otherwise)
    {
        if (this == AwsEventsActivateEventSource) onAwsEventsActivateEventSource();
        else otherwise(Value);
    }
}
