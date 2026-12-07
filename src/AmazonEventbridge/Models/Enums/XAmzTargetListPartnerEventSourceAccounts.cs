using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPartnerEventSourceAccounts>))]
public sealed class XAmzTargetListPartnerEventSourceAccounts : OpenStringEnum<XAmzTargetListPartnerEventSourceAccounts>
{
    private XAmzTargetListPartnerEventSourceAccounts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPartnerEventSourceAccounts AwsEventsListPartnerEventSourceAccounts = new(
        "AWSEvents.ListPartnerEventSourceAccounts");

    public TResult Match<TResult>(Func<TResult> onAwsEventsListPartnerEventSourceAccounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsEventsListPartnerEventSourceAccounts => onAwsEventsListPartnerEventSourceAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsEventsListPartnerEventSourceAccounts, Action<string> otherwise)
    {
        if (this == AwsEventsListPartnerEventSourceAccounts) onAwsEventsListPartnerEventSourceAccounts();
        else otherwise(Value);
    }
}
