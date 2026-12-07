using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The current state of the replay.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonEventBridgeReplayApi>))]
public sealed class StateAmazonEventBridgeReplayApi : OpenStringEnum<StateAmazonEventBridgeReplayApi>
{
    private StateAmazonEventBridgeReplayApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonEventBridgeReplayApi Starting = new("STARTING");

    public static readonly StateAmazonEventBridgeReplayApi Running = new("RUNNING");

    public static readonly StateAmazonEventBridgeReplayApi Cancelling = new("CANCELLING");

    public static readonly StateAmazonEventBridgeReplayApi Completed = new("COMPLETED");

    public static readonly StateAmazonEventBridgeReplayApi Cancelled = new("CANCELLED");

    public static readonly StateAmazonEventBridgeReplayApi Failed = new("FAILED");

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
