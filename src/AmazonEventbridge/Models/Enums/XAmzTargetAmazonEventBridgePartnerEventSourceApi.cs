using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgePartnerEventSourceApi>))]
public sealed class XAmzTargetAmazonEventBridgePartnerEventSourceApi : OpenStringEnum<XAmzTargetAmazonEventBridgePartnerEventSourceApi>
{
    private XAmzTargetAmazonEventBridgePartnerEventSourceApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgePartnerEventSourceApi AwsEventsCreatePartnerEventSource = new(
        "AWSEvents.CreatePartnerEventSource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsCreatePartnerEventSource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsCreatePartnerEventSource => onAwsEventsCreatePartnerEventSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsCreatePartnerEventSource, Action<string> otherwise)
    {
        if (this == AwsEventsCreatePartnerEventSource) onAwsEventsCreatePartnerEventSource();
        else otherwise(Value);
    }
}
