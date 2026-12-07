using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeEventsApi>))]
public sealed class XAmzTargetAmazonEventBridgeEventsApi : OpenStringEnum<XAmzTargetAmazonEventBridgeEventsApi>
{
    private XAmzTargetAmazonEventBridgeEventsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeEventsApi AwsEventsPutEvents = new("AWSEvents.PutEvents");

    public TResult Match<TResult>(Func<TResult> onAwsEventsPutEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsPutEvents => onAwsEventsPutEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsPutEvents, Action<string> otherwise)
    {
        if (this == AwsEventsPutEvents) onAwsEventsPutEvents();
        else otherwise(Value);
    }
}
