using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeApiDestination>))]
public sealed class XAmzTargetDescribeApiDestination : OpenStringEnum<XAmzTargetDescribeApiDestination>
{
    private XAmzTargetDescribeApiDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeApiDestination AwsEventsDescribeApiDestination = new(
        "AWSEvents.DescribeApiDestination");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribeApiDestination, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribeApiDestination => onAwsEventsDescribeApiDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribeApiDestination, Action<string> otherwise)
    {
        if (this == AwsEventsDescribeApiDestination) onAwsEventsDescribeApiDestination();
        else otherwise(Value);
    }
}
