using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AwsEventsTagResource = new("AWSEvents.TagResource");

    public TResult Match<TResult>(Func<TResult> onAwsEventsTagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsTagResource => onAwsEventsTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsTagResource, Action<string> otherwise)
    {
        if (this == AwsEventsTagResource) onAwsEventsTagResource();
        else otherwise(Value);
    }
}
