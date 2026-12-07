using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListConnections>))]
public sealed class XAmzTargetListConnections : OpenStringEnum<XAmzTargetListConnections>
{
    private XAmzTargetListConnections(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListConnections AwsEventsListConnections = new("AWSEvents.ListConnections");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListConnections, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListConnections => onAwsEventsListConnections(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListConnections, Action<string> otherwise)
    {
        if (this == AwsEventsListConnections) onAwsEventsListConnections();
        else otherwise(Value);
    }
}
