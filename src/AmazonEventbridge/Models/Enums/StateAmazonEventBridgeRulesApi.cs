using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// Specifies whether the rule is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEventBridgeRulesApi>))]
public sealed class StateAmazonEventBridgeRulesApi : OpenStringEnum<StateAmazonEventBridgeRulesApi>
{
    private StateAmazonEventBridgeRulesApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEventBridgeRulesApi Enabled = new("ENABLED");

    public static readonly StateAmazonEventBridgeRulesApi Disabled = new("DISABLED");

    public static readonly StateAmazonEventBridgeRulesApi EnabledWithAllCloudtrailManagementEvents = new(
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
