using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AwsEventsCreateApiDestination = new("AWSEvents.CreateApiDestination");

    public TResult Match<TResult>(Func<TResult> onAwsEventsCreateApiDestination, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsCreateApiDestination => onAwsEventsCreateApiDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsCreateApiDestination, Action<string> otherwise)
    {
        if (this == AwsEventsCreateApiDestination) onAwsEventsCreateApiDestination();
        else otherwise(Value);
    }
}
