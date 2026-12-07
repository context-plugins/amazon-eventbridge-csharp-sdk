using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource AwsEventsListTagsForResource = new(
        "AWSEvents.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListTagsForResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListTagsForResource => onAwsEventsListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListTagsForResource, Action<string> otherwise)
    {
        if (this == AwsEventsListTagsForResource) onAwsEventsListTagsForResource();
        else otherwise(Value);
    }
}
