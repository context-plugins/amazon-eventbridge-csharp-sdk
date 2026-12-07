using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEndpoints>))]
public sealed class XAmzTargetListEndpoints : OpenStringEnum<XAmzTargetListEndpoints>
{
    private XAmzTargetListEndpoints(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEndpoints AwsEventsListEndpoints = new("AWSEvents.ListEndpoints");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListEndpoints, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListEndpoints => onAwsEventsListEndpoints(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListEndpoints, Action<string> otherwise)
    {
        if (this == AwsEventsListEndpoints) onAwsEventsListEndpoints();
        else otherwise(Value);
    }
}
