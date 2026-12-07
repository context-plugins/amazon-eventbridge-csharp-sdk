using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeReplay>))]
public sealed class XAmzTargetDescribeReplay : OpenStringEnum<XAmzTargetDescribeReplay>
{
    private XAmzTargetDescribeReplay(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeReplay AwsEventsDescribeReplay = new("AWSEvents.DescribeReplay");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribeReplay, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribeReplay => onAwsEventsDescribeReplay(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribeReplay, Action<string> otherwise)
    {
        if (this == AwsEventsDescribeReplay) onAwsEventsDescribeReplay();
        else otherwise(Value);
    }
}
