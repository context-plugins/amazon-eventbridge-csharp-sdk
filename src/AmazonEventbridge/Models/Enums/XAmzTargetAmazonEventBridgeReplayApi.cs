using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeReplayApi>))]
public sealed class XAmzTargetAmazonEventBridgeReplayApi : OpenStringEnum<XAmzTargetAmazonEventBridgeReplayApi>
{
    private XAmzTargetAmazonEventBridgeReplayApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeReplayApi AwsEventsCancelReplay = new("AWSEvents.CancelReplay");

    public TResult Match<TResult>(Func<TResult> onAwsEventsCancelReplay, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsCancelReplay => onAwsEventsCancelReplay(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsCancelReplay, Action<string> otherwise)
    {
        if (this == AwsEventsCancelReplay) onAwsEventsCancelReplay();
        else otherwise(Value);
    }
}
