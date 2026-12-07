using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRule>))]
public sealed class XAmzTargetDescribeRule : OpenStringEnum<XAmzTargetDescribeRule>
{
    private XAmzTargetDescribeRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRule AwsEventsDescribeRule = new("AWSEvents.DescribeRule");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribeRule, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribeRule => onAwsEventsDescribeRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribeRule, Action<string> otherwise)
    {
        if (this == AwsEventsDescribeRule) onAwsEventsDescribeRule();
        else otherwise(Value);
    }
}
