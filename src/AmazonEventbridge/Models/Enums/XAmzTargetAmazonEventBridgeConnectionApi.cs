using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeConnectionApi>))]
public sealed class XAmzTargetAmazonEventBridgeConnectionApi : OpenStringEnum<XAmzTargetAmazonEventBridgeConnectionApi>
{
    private XAmzTargetAmazonEventBridgeConnectionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeConnectionApi AwsEventsCreateConnection = new(
        "AWSEvents.CreateConnection");

    public TResult Match<TResult>(Func<TResult> onAwsEventsCreateConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsCreateConnection => onAwsEventsCreateConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsCreateConnection, Action<string> otherwise)
    {
        if (this == AwsEventsCreateConnection) onAwsEventsCreateConnection();
        else otherwise(Value);
    }
}
