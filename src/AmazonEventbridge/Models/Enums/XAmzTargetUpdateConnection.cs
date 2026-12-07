using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateConnection>))]
public sealed class XAmzTargetUpdateConnection : OpenStringEnum<XAmzTargetUpdateConnection>
{
    private XAmzTargetUpdateConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateConnection AwsEventsUpdateConnection = new("AWSEvents.UpdateConnection");

    public TResult Match<TResult>(Func<TResult> onAwsEventsUpdateConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsUpdateConnection => onAwsEventsUpdateConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsUpdateConnection, Action<string> otherwise)
    {
        if (this == AwsEventsUpdateConnection) onAwsEventsUpdateConnection();
        else otherwise(Value);
    }
}
