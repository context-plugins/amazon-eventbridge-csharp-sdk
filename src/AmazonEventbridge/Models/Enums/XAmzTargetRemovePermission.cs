using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemovePermission>))]
public sealed class XAmzTargetRemovePermission : OpenStringEnum<XAmzTargetRemovePermission>
{
    private XAmzTargetRemovePermission(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemovePermission AwsEventsRemovePermission = new("AWSEvents.RemovePermission");

    public TResult Match<TResult>(Func<TResult> onAwsEventsRemovePermission, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsRemovePermission => onAwsEventsRemovePermission(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsRemovePermission, Action<string> otherwise)
    {
        if (this == AwsEventsRemovePermission) onAwsEventsRemovePermission();
        else otherwise(Value);
    }
}
