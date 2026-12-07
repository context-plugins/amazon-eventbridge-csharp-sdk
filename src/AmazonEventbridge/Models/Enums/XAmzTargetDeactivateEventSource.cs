using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeactivateEventSource>))]
public sealed class XAmzTargetDeactivateEventSource : OpenStringEnum<XAmzTargetDeactivateEventSource>
{
    private XAmzTargetDeactivateEventSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeactivateEventSource AwsEventsDeactivateEventSource = new(
        "AWSEvents.DeactivateEventSource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeactivateEventSource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeactivateEventSource => onAwsEventsDeactivateEventSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeactivateEventSource, Action<string> otherwise)
    {
        if (this == AwsEventsDeactivateEventSource) onAwsEventsDeactivateEventSource();
        else otherwise(Value);
    }
}
