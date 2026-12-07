using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveTargets>))]
public sealed class XAmzTargetRemoveTargets : OpenStringEnum<XAmzTargetRemoveTargets>
{
    private XAmzTargetRemoveTargets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveTargets AwsEventsRemoveTargets = new("AWSEvents.RemoveTargets");

    public TResult Match<TResult>(Func<TResult> onAwsEventsRemoveTargets, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsRemoveTargets => onAwsEventsRemoveTargets(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsRemoveTargets, Action<string> otherwise)
    {
        if (this == AwsEventsRemoveTargets) onAwsEventsRemoveTargets();
        else otherwise(Value);
    }
}
