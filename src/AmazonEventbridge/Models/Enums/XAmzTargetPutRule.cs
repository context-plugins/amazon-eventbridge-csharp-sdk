using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutRule>))]
public sealed class XAmzTargetPutRule : OpenStringEnum<XAmzTargetPutRule>
{
    private XAmzTargetPutRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutRule AwsEventsPutRule = new("AWSEvents.PutRule");

    public TResult Match<TResult>(Func<TResult> onAwsEventsPutRule, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsPutRule => onAwsEventsPutRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsPutRule, Action<string> otherwise)
    {
        if (this == AwsEventsPutRule) onAwsEventsPutRule();
        else otherwise(Value);
    }
}
