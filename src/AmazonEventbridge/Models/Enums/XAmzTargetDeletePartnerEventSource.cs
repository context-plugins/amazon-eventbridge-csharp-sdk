using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePartnerEventSource>))]
public sealed class XAmzTargetDeletePartnerEventSource : OpenStringEnum<XAmzTargetDeletePartnerEventSource>
{
    private XAmzTargetDeletePartnerEventSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePartnerEventSource AwsEventsDeletePartnerEventSource = new(
        "AWSEvents.DeletePartnerEventSource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeletePartnerEventSource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeletePartnerEventSource => onAwsEventsDeletePartnerEventSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeletePartnerEventSource, Action<string> otherwise)
    {
        if (this == AwsEventsDeletePartnerEventSource) onAwsEventsDeletePartnerEventSource();
        else otherwise(Value);
    }
}
