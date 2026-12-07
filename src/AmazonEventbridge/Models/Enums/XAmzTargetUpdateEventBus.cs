using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEventBus>))]
public sealed class XAmzTargetUpdateEventBus : OpenStringEnum<XAmzTargetUpdateEventBus>
{
    private XAmzTargetUpdateEventBus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEventBus AwsEventsUpdateEventBus = new("AWSEvents.UpdateEventBus");

    public TResult Match<TResult>(Func<TResult> onAwsEventsUpdateEventBus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsUpdateEventBus => onAwsEventsUpdateEventBus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsUpdateEventBus, Action<string> otherwise)
    {
        if (this == AwsEventsUpdateEventBus) onAwsEventsUpdateEventBus();
        else otherwise(Value);
    }
}
