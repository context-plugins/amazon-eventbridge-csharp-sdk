using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListArchives>))]
public sealed class XAmzTargetListArchives : OpenStringEnum<XAmzTargetListArchives>
{
    private XAmzTargetListArchives(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListArchives AwsEventsListArchives = new("AWSEvents.ListArchives");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListArchives, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListArchives => onAwsEventsListArchives(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListArchives, Action<string> otherwise)
    {
        if (this == AwsEventsListArchives) onAwsEventsListArchives();
        else otherwise(Value);
    }
}
