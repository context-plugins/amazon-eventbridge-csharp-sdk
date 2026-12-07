using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeConnection>))]
public sealed class XAmzTargetDescribeConnection : OpenStringEnum<XAmzTargetDescribeConnection>
{
    private XAmzTargetDescribeConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeConnection AwsEventsDescribeConnection = new(
        "AWSEvents.DescribeConnection");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribeConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribeConnection => onAwsEventsDescribeConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribeConnection, Action<string> otherwise)
    {
        if (this == AwsEventsDescribeConnection) onAwsEventsDescribeConnection();
        else otherwise(Value);
    }
}
