using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeTargetsApi>))]
public sealed class XAmzTargetAmazonEventBridgeTargetsApi : OpenStringEnum<XAmzTargetAmazonEventBridgeTargetsApi>
{
    private XAmzTargetAmazonEventBridgeTargetsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeTargetsApi AwsEventsListTargetsByRule = new(
        "AWSEvents.ListTargetsByRule");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListTargetsByRule, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListTargetsByRule => onAwsEventsListTargetsByRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListTargetsByRule, Action<string> otherwise)
    {
        if (this == AwsEventsListTargetsByRule) onAwsEventsListTargetsByRule();
        else otherwise(Value);
    }
}
