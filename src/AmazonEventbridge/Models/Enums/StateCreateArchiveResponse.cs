using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the archive that was created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCreateArchiveResponse>))]
public sealed class StateCreateArchiveResponse : OpenStringEnum<StateCreateArchiveResponse>
{
    private StateCreateArchiveResponse(string value) : base(value)
    {
    }

    public static readonly StateCreateArchiveResponse Enabled = new("ENABLED");

    public static readonly StateCreateArchiveResponse Disabled = new("DISABLED");

    public static readonly StateCreateArchiveResponse Creating = new("CREATING");

    public static readonly StateCreateArchiveResponse Updating = new("UPDATING");

    public static readonly StateCreateArchiveResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StateCreateArchiveResponse UpdateFailed = new("UPDATE_FAILED");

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
