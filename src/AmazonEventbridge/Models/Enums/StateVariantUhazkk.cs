using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the archive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVariantUhazkk>))]
public sealed class StateVariantUhazkk : OpenStringEnum<StateVariantUhazkk>
{
    private StateVariantUhazkk(string value) : base(value)
    {
    }

    public static readonly StateVariantUhazkk Enabled = new("ENABLED");

    public static readonly StateVariantUhazkk Disabled = new("DISABLED");

    public static readonly StateVariantUhazkk Creating = new("CREATING");

    public static readonly StateVariantUhazkk Updating = new("UPDATING");

    public static readonly StateVariantUhazkk CreateFailed = new("CREATE_FAILED");

    public static readonly StateVariantUhazkk UpdateFailed = new("UPDATE_FAILED");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onDisabled,
        Action onCreating,
        Action onUpdating,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else otherwise(Value);
    }
}
