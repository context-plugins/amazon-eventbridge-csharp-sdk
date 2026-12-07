using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the replay.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVariantOgvhei>))]
public sealed class StateVariantOgvhei : OpenStringEnum<StateVariantOgvhei>
{
    private StateVariantOgvhei(string value) : base(value)
    {
    }

    public static readonly StateVariantOgvhei Starting = new("STARTING");

    public static readonly StateVariantOgvhei Running = new("RUNNING");

    public static readonly StateVariantOgvhei Cancelling = new("CANCELLING");

    public static readonly StateVariantOgvhei Completed = new("COMPLETED");

    public static readonly StateVariantOgvhei Cancelled = new("CANCELLED");

    public static readonly StateVariantOgvhei Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onStarting,
        Func<TResult> onRunning,
        Func<TResult> onCancelling,
        Func<TResult> onCompleted,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Starting => onStarting(),
            _ when this == Running => onRunning(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Completed => onCompleted(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onStarting,
        Action onRunning,
        Action onCancelling,
        Action onCompleted,
        Action onCancelled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Starting) onStarting();
        else if (this == Running) onRunning();
        else if (this == Cancelling) onCancelling();
        else if (this == Completed) onCompleted();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
