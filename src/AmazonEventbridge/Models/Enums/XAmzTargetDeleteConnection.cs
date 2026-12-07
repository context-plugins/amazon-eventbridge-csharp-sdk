using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteConnection>))]
public sealed class XAmzTargetDeleteConnection : OpenStringEnum<XAmzTargetDeleteConnection>
{
    private XAmzTargetDeleteConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteConnection AwsEventsDeleteConnection = new("AWSEvents.DeleteConnection");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeleteConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeleteConnection => onAwsEventsDeleteConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeleteConnection, Action<string> otherwise)
    {
        if (this == AwsEventsDeleteConnection) onAwsEventsDeleteConnection();
        else otherwise(Value);
    }
}
