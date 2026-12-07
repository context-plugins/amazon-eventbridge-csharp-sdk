using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTestEventPattern>))]
public sealed class XAmzTargetTestEventPattern : OpenStringEnum<XAmzTargetTestEventPattern>
{
    private XAmzTargetTestEventPattern(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTestEventPattern AwsEventsTestEventPattern = new("AWSEvents.TestEventPattern");

    public TResult Match<TResult>(Func<TResult> onAwsEventsTestEventPattern, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsTestEventPattern => onAwsEventsTestEventPattern(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsTestEventPattern, Action<string> otherwise)
    {
        if (this == AwsEventsTestEventPattern) onAwsEventsTestEventPattern();
        else otherwise(Value);
    }
}
