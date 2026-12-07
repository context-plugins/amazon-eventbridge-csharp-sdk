using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableRule>))]
public sealed class XAmzTargetEnableRule : OpenStringEnum<XAmzTargetEnableRule>
{
    private XAmzTargetEnableRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableRule AwsEventsEnableRule = new("AWSEvents.EnableRule");

    public TResult Match<TResult>(Func<TResult> onAwsEventsEnableRule, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsEnableRule => onAwsEventsEnableRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsEnableRule, Action<string> otherwise)
    {
        if (this == AwsEventsEnableRule) onAwsEventsEnableRule();
        else otherwise(Value);
    }
}
