using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEventSources>))]
public sealed class XAmzTargetListEventSources : OpenStringEnum<XAmzTargetListEventSources>
{
    private XAmzTargetListEventSources(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEventSources AwsEventsListEventSources = new("AWSEvents.ListEventSources");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListEventSources, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListEventSources => onAwsEventsListEventSources(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListEventSources, Action<string> otherwise)
    {
        if (this == AwsEventsListEventSources) onAwsEventsListEventSources();
        else otherwise(Value);
    }
}
