using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEventBus>))]
public sealed class XAmzTargetDeleteEventBus : OpenStringEnum<XAmzTargetDeleteEventBus>
{
    private XAmzTargetDeleteEventBus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEventBus AwsEventsDeleteEventBus = new("AWSEvents.DeleteEventBus");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeleteEventBus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeleteEventBus => onAwsEventsDeleteEventBus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeleteEventBus, Action<string> otherwise)
    {
        if (this == AwsEventsDeleteEventBus) onAwsEventsDeleteEventBus();
        else otherwise(Value);
    }
}
