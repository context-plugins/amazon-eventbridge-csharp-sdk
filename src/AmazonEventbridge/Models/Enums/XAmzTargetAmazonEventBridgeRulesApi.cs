using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeRulesApi>))]
public sealed class XAmzTargetAmazonEventBridgeRulesApi : OpenStringEnum<XAmzTargetAmazonEventBridgeRulesApi>
{
    private XAmzTargetAmazonEventBridgeRulesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeRulesApi AwsEventsDeleteRule = new("AWSEvents.DeleteRule");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeleteRule, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeleteRule => onAwsEventsDeleteRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeleteRule, Action<string> otherwise)
    {
        if (this == AwsEventsDeleteRule) onAwsEventsDeleteRule();
        else otherwise(Value);
    }
}
