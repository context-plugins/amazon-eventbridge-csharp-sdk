using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the rule. Valid values include: DISABLED: The rule is disabled. EventBridge does not match any events against the rule. ENABLED: The rule is enabled. EventBridge matches events against the rule, except for Amazon Web Services management events delivered through CloudTrail. ENABLED_WITH_ALL_CLOUDTRAIL_MANAGEMENT_EVENTS: The rule is enabled for all events, including Amazon Web Services management events delivered through CloudTrail. Management events provide visibility into management operations that are performed on resources in your Amazon Web Services account. These are also know
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVariantOmkasg>))]
public sealed class StateVariantOmkasg : OpenStringEnum<StateVariantOmkasg>
{
    private StateVariantOmkasg(string value) : base(value)
    {
    }

    public static readonly StateVariantOmkasg Enabled = new("ENABLED");

    public static readonly StateVariantOmkasg Disabled = new("DISABLED");

    public static readonly StateVariantOmkasg EnabledWithAllCloudtrailManagementEvents = new(
        "ENABLED_WITH_ALL_CLOUDTRAIL_MANAGEMENT_EVENTS");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onEnabledWithAllCloudtrailManagementEvents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == EnabledWithAllCloudtrailManagementEvents => onEnabledWithAllCloudtrailManagementEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onDisabled,
        Action onEnabledWithAllCloudtrailManagementEvents,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == EnabledWithAllCloudtrailManagementEvents) onEnabledWithAllCloudtrailManagementEvents();
        else otherwise(Value);
    }
}
