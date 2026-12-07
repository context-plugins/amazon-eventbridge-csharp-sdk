using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The level of logging detail to include. This applies to all log destinations for the event bus. For more information, see Specifying event bus log level in the EventBridge User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Level>))]
public sealed class Level : OpenStringEnum<Level>
{
    private Level(string value) : base(value)
    {
    }

    public static readonly Level Off = new("OFF");

    public static readonly Level Error = new("ERROR");

    public static readonly Level Info = new("INFO");

    public static readonly Level Trace = new("TRACE");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onError,
        Func<TResult> onInfo,
        Func<TResult> onTrace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == Error => onError(),
            _ when this == Info => onInfo(),
            _ when this == Trace => onTrace(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onError, Action onInfo, Action onTrace, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == Error) onError();
        else if (this == Info) onInfo();
        else if (this == Trace) onTrace();
        else otherwise(Value);
    }
}
