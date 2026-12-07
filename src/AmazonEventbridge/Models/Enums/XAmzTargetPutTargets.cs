using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutTargets>))]
public sealed class XAmzTargetPutTargets : OpenStringEnum<XAmzTargetPutTargets>
{
    private XAmzTargetPutTargets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutTargets AwsEventsPutTargets = new("AWSEvents.PutTargets");

    public TResult Match<TResult>(Func<TResult> onAwsEventsPutTargets, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsPutTargets => onAwsEventsPutTargets(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsPutTargets, Action<string> otherwise)
    {
        if (this == AwsEventsPutTargets) onAwsEventsPutTargets();
        else otherwise(Value);
    }
}
