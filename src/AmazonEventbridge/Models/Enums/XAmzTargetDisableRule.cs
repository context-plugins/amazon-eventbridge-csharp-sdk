using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableRule>))]
public sealed class XAmzTargetDisableRule : OpenStringEnum<XAmzTargetDisableRule>
{
    private XAmzTargetDisableRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableRule AwsEventsDisableRule = new("AWSEvents.DisableRule");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDisableRule, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDisableRule => onAwsEventsDisableRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDisableRule, Action<string> otherwise)
    {
        if (this == AwsEventsDisableRule) onAwsEventsDisableRule();
        else otherwise(Value);
    }
}
