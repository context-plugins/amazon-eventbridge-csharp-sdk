using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// Whether EventBridge include detailed event information in the records it generates. Detailed data can be useful for troubleshooting and debugging. This information includes details of the event itself, as well as target details. For more information, see Including detail data in event bus logs in the EventBridge User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncludeDetail>))]
public sealed class IncludeDetail : OpenStringEnum<IncludeDetail>
{
    private IncludeDetail(string value) : base(value)
    {
    }

    public static readonly IncludeDetail None = new("NONE");

    public static readonly IncludeDetail Full = new("FULL");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onFull, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Full => onFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onFull, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Full) onFull();
        else otherwise(Value);
    }
}
