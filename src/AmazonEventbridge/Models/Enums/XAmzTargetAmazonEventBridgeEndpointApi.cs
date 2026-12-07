using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeEndpointApi>))]
public sealed class XAmzTargetAmazonEventBridgeEndpointApi : OpenStringEnum<XAmzTargetAmazonEventBridgeEndpointApi>
{
    private XAmzTargetAmazonEventBridgeEndpointApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeEndpointApi AwsEventsCreateEndpoint = new(
        "AWSEvents.CreateEndpoint");

    public TResult Match<TResult>(Func<TResult> onAwsEventsCreateEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsCreateEndpoint => onAwsEventsCreateEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsCreateEndpoint, Action<string> otherwise)
    {
        if (this == AwsEventsCreateEndpoint) onAwsEventsCreateEndpoint();
        else otherwise(Value);
    }
}
