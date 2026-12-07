using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListReplays>))]
public sealed class XAmzTargetListReplays : OpenStringEnum<XAmzTargetListReplays>
{
    private XAmzTargetListReplays(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListReplays AwsEventsListReplays = new("AWSEvents.ListReplays");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListReplays, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListReplays => onAwsEventsListReplays(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListReplays, Action<string> otherwise)
    {
        if (this == AwsEventsListReplays) onAwsEventsListReplays();
        else otherwise(Value);
    }
}
