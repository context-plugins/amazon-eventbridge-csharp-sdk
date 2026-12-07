using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEndpoint>))]
public sealed class XAmzTargetDeleteEndpoint : OpenStringEnum<XAmzTargetDeleteEndpoint>
{
    private XAmzTargetDeleteEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEndpoint AwsEventsDeleteEndpoint = new("AWSEvents.DeleteEndpoint");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeleteEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeleteEndpoint => onAwsEventsDeleteEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeleteEndpoint, Action<string> otherwise)
    {
        if (this == AwsEventsDeleteEndpoint) onAwsEventsDeleteEndpoint();
        else otherwise(Value);
    }
}
