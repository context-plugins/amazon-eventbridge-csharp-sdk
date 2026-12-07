using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteApiDestination>))]
public sealed class XAmzTargetDeleteApiDestination : OpenStringEnum<XAmzTargetDeleteApiDestination>
{
    private XAmzTargetDeleteApiDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteApiDestination AwsEventsDeleteApiDestination = new(
        "AWSEvents.DeleteApiDestination");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeleteApiDestination, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeleteApiDestination => onAwsEventsDeleteApiDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeleteApiDestination, Action<string> otherwise)
    {
        if (this == AwsEventsDeleteApiDestination) onAwsEventsDeleteApiDestination();
        else otherwise(Value);
    }
}
