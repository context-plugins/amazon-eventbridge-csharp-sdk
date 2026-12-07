using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateApiDestination>))]
public sealed class XAmzTargetUpdateApiDestination : OpenStringEnum<XAmzTargetUpdateApiDestination>
{
    private XAmzTargetUpdateApiDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateApiDestination AwsEventsUpdateApiDestination = new(
        "AWSEvents.UpdateApiDestination");

    public TResult Match<TResult>(Func<TResult> onAwsEventsUpdateApiDestination, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsUpdateApiDestination => onAwsEventsUpdateApiDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsUpdateApiDestination, Action<string> otherwise)
    {
        if (this == AwsEventsUpdateApiDestination) onAwsEventsUpdateApiDestination();
        else otherwise(Value);
    }
}
