using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEndpoint>))]
public sealed class XAmzTargetUpdateEndpoint : OpenStringEnum<XAmzTargetUpdateEndpoint>
{
    private XAmzTargetUpdateEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEndpoint AwsEventsUpdateEndpoint = new("AWSEvents.UpdateEndpoint");

    public TResult Match<TResult>(Func<TResult> onAwsEventsUpdateEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsUpdateEndpoint => onAwsEventsUpdateEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsUpdateEndpoint, Action<string> otherwise)
    {
        if (this == AwsEventsUpdateEndpoint) onAwsEventsUpdateEndpoint();
        else otherwise(Value);
    }
}
