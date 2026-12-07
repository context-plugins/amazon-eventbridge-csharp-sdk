using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartReplay>))]
public sealed class XAmzTargetStartReplay : OpenStringEnum<XAmzTargetStartReplay>
{
    private XAmzTargetStartReplay(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartReplay AwsEventsStartReplay = new("AWSEvents.StartReplay");

    public TResult Match<TResult>(Func<TResult> onAwsEventsStartReplay, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsStartReplay => onAwsEventsStartReplay(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsStartReplay, Action<string> otherwise)
    {
        if (this == AwsEventsStartReplay) onAwsEventsStartReplay();
        else otherwise(Value);
    }
}
