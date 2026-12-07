using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateArchive>))]
public sealed class XAmzTargetUpdateArchive : OpenStringEnum<XAmzTargetUpdateArchive>
{
    private XAmzTargetUpdateArchive(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateArchive AwsEventsUpdateArchive = new("AWSEvents.UpdateArchive");

    public TResult Match<TResult>(Func<TResult> onAwsEventsUpdateArchive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsUpdateArchive => onAwsEventsUpdateArchive(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsUpdateArchive, Action<string> otherwise)
    {
        if (this == AwsEventsUpdateArchive) onAwsEventsUpdateArchive();
        else otherwise(Value);
    }
}
