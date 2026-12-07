using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEventBridgeArchivesApi>))]
public sealed class XAmzTargetAmazonEventBridgeArchivesApi : OpenStringEnum<XAmzTargetAmazonEventBridgeArchivesApi>
{
    private XAmzTargetAmazonEventBridgeArchivesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEventBridgeArchivesApi AwsEventsCreateArchive = new(
        "AWSEvents.CreateArchive");

    public TResult Match<TResult>(Func<TResult> onAwsEventsCreateArchive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsCreateArchive => onAwsEventsCreateArchive(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsCreateArchive, Action<string> otherwise)
    {
        if (this == AwsEventsCreateArchive) onAwsEventsCreateArchive();
        else otherwise(Value);
    }
}
