using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRules>))]
public sealed class XAmzTargetListRules : OpenStringEnum<XAmzTargetListRules>
{
    private XAmzTargetListRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRules AwsEventsListRules = new("AWSEvents.ListRules");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListRules, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListRules => onAwsEventsListRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListRules, Action<string> otherwise)
    {
        if (this == AwsEventsListRules) onAwsEventsListRules();
        else otherwise(Value);
    }
}
