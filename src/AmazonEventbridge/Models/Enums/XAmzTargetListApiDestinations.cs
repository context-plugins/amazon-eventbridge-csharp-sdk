using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListApiDestinations>))]
public sealed class XAmzTargetListApiDestinations : OpenStringEnum<XAmzTargetListApiDestinations>
{
    private XAmzTargetListApiDestinations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListApiDestinations AwsEventsListApiDestinations = new(
        "AWSEvents.ListApiDestinations");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListApiDestinations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListApiDestinations => onAwsEventsListApiDestinations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListApiDestinations, Action<string> otherwise)
    {
        if (this == AwsEventsListApiDestinations) onAwsEventsListApiDestinations();
        else otherwise(Value);
    }
}
