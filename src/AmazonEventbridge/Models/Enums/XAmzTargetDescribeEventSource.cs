using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventSource>))]
public sealed class XAmzTargetDescribeEventSource : OpenStringEnum<XAmzTargetDescribeEventSource>
{
    private XAmzTargetDescribeEventSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventSource AwsEventsDescribeEventSource = new(
        "AWSEvents.DescribeEventSource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribeEventSource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribeEventSource => onAwsEventsDescribeEventSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribeEventSource, Action<string> otherwise)
    {
        if (this == AwsEventsDescribeEventSource) onAwsEventsDescribeEventSource();
        else otherwise(Value);
    }
}
