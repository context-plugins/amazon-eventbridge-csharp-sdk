using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPartnerEventSources>))]
public sealed class XAmzTargetListPartnerEventSources : OpenStringEnum<XAmzTargetListPartnerEventSources>
{
    private XAmzTargetListPartnerEventSources(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPartnerEventSources AwsEventsListPartnerEventSources = new(
        "AWSEvents.ListPartnerEventSources");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListPartnerEventSources, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListPartnerEventSources => onAwsEventsListPartnerEventSources(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListPartnerEventSources, Action<string> otherwise)
    {
        if (this == AwsEventsListPartnerEventSources) onAwsEventsListPartnerEventSources();
        else otherwise(Value);
    }
}
