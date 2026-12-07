using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutPermission>))]
public sealed class XAmzTargetPutPermission : OpenStringEnum<XAmzTargetPutPermission>
{
    private XAmzTargetPutPermission(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutPermission AwsEventsPutPermission = new("AWSEvents.PutPermission");

    public TResult Match<TResult>(Func<TResult> onAwsEventsPutPermission, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsPutPermission => onAwsEventsPutPermission(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsPutPermission, Action<string> otherwise)
    {
        if (this == AwsEventsPutPermission) onAwsEventsPutPermission();
        else otherwise(Value);
    }
}
