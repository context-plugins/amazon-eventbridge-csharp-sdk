using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutPartnerEvents>))]
public sealed class XAmzTargetPutPartnerEvents : OpenStringEnum<XAmzTargetPutPartnerEvents>
{
    private XAmzTargetPutPartnerEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutPartnerEvents AwsEventsPutPartnerEvents = new("AWSEvents.PutPartnerEvents");

    public TResult Match<TResult>(Func<TResult> onAwsEventsPutPartnerEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsPutPartnerEvents => onAwsEventsPutPartnerEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsPutPartnerEvents, Action<string> otherwise)
    {
        if (this == AwsEventsPutPartnerEvents) onAwsEventsPutPartnerEvents();
        else otherwise(Value);
    }
}
