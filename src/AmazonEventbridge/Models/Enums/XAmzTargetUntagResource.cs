using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AwsEventsUntagResource = new("AWSEvents.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsUntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsUntagResource => onAwsEventsUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsUntagResource, Action<string> otherwise)
    {
        if (this == AwsEventsUntagResource) onAwsEventsUntagResource();
        else otherwise(Value);
    }
}
