using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeArchive>))]
public sealed class XAmzTargetDescribeArchive : OpenStringEnum<XAmzTargetDescribeArchive>
{
    private XAmzTargetDescribeArchive(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeArchive AwsEventsDescribeArchive = new("AWSEvents.DescribeArchive");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDescribeArchive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDescribeArchive => onAwsEventsDescribeArchive(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDescribeArchive, Action<string> otherwise)
    {
        if (this == AwsEventsDescribeArchive) onAwsEventsDescribeArchive();
        else otherwise(Value);
    }
}
