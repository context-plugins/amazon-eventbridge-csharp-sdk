using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRuleNamesByTarget>))]
public sealed class XAmzTargetListRuleNamesByTarget : OpenStringEnum<XAmzTargetListRuleNamesByTarget>
{
    private XAmzTargetListRuleNamesByTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRuleNamesByTarget AwsEventsListRuleNamesByTarget = new(
        "AWSEvents.ListRuleNamesByTarget");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListRuleNamesByTarget, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListRuleNamesByTarget => onAwsEventsListRuleNamesByTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListRuleNamesByTarget, Action<string> otherwise)
    {
        if (this == AwsEventsListRuleNamesByTarget) onAwsEventsListRuleNamesByTarget();
        else otherwise(Value);
    }
}
