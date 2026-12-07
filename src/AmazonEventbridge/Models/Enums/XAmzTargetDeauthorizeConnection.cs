using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeauthorizeConnection>))]
public sealed class XAmzTargetDeauthorizeConnection : OpenStringEnum<XAmzTargetDeauthorizeConnection>
{
    private XAmzTargetDeauthorizeConnection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeauthorizeConnection AwsEventsDeauthorizeConnection = new(
        "AWSEvents.DeauthorizeConnection");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeauthorizeConnection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeauthorizeConnection => onAwsEventsDeauthorizeConnection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeauthorizeConnection, Action<string> otherwise)
    {
        if (this == AwsEventsDeauthorizeConnection) onAwsEventsDeauthorizeConnection();
        else otherwise(Value);
    }
}
