using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateEventBus>))]
public sealed class XAmzTargetCreateEventBus : OpenStringEnum<XAmzTargetCreateEventBus>
{
    private XAmzTargetCreateEventBus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateEventBus AwsEventsCreateEventBus = new("AWSEvents.CreateEventBus");

    public TResult Match<TResult>(Func<TResult> onAwsEventsCreateEventBus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsCreateEventBus => onAwsEventsCreateEventBus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsCreateEventBus, Action<string> otherwise)
    {
        if (this == AwsEventsCreateEventBus) onAwsEventsCreateEventBus();
        else otherwise(Value);
    }
}
