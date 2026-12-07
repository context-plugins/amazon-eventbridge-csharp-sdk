using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePartnerEventSource>))]
public sealed class XAmzTargetDescribePartnerEventSource : OpenStringEnum<XAmzTargetDescribePartnerEventSource>
{
    private XAmzTargetDescribePartnerEventSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePartnerEventSource AwsEventsDescribePartnerEventSource = new(
        "AWSEvents.DescribePartnerEventSource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribePartnerEventSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribePartnerEventSource => onAwsEventsDescribePartnerEventSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribePartnerEventSource, Action<string> otherwise)
    {
        if (this == AwsEventsDescribePartnerEventSource) onAwsEventsDescribePartnerEventSource();
        else otherwise(Value);
    }
}
