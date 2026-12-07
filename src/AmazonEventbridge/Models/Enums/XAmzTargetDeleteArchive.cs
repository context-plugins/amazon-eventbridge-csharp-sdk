using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteArchive>))]
public sealed class XAmzTargetDeleteArchive : OpenStringEnum<XAmzTargetDeleteArchive>
{
    private XAmzTargetDeleteArchive(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteArchive AwsEventsDeleteArchive = new("AWSEvents.DeleteArchive");

    public TResult Match<TResult>(Func<TResult> onAwsEventsDeleteArchive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsDeleteArchive => onAwsEventsDeleteArchive(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsDeleteArchive, Action<string> otherwise)
    {
        if (this == AwsEventsDeleteArchive) onAwsEventsDeleteArchive();
        else otherwise(Value);
    }
}
