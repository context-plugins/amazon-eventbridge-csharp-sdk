using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventBus>))]
public sealed class XAmzTargetDescribeEventBus : OpenStringEnum<XAmzTargetDescribeEventBus>
{
    private XAmzTargetDescribeEventBus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventBus AwsEventsDescribeEventBus = new("AWSEvents.DescribeEventBus");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribeEventBus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribeEventBus => onAwsEventsDescribeEventBus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribeEventBus, Action<string> otherwise)
    {
        if (this == AwsEventsDescribeEventBus) onAwsEventsDescribeEventBus();
        else otherwise(Value);
    }
}
