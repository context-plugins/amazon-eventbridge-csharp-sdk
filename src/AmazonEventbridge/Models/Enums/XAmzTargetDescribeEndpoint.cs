using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEndpoint>))]
public sealed class XAmzTargetDescribeEndpoint : OpenStringEnum<XAmzTargetDescribeEndpoint>
{
    private XAmzTargetDescribeEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEndpoint AwsEventsDescribeEndpoint = new("AWSEvents.DescribeEndpoint");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribeEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribeEndpoint => onAwsEventsDescribeEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribeEndpoint, Action<string> otherwise)
    {
        if (this == AwsEventsDescribeEndpoint) onAwsEventsDescribeEndpoint();
        else otherwise(Value);
    }
}
