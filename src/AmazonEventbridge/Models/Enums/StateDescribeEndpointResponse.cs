using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The current state of the endpoint you asked for information about.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateDescribeEndpointResponse>))]
public sealed class StateDescribeEndpointResponse : OpenStringEnum<StateDescribeEndpointResponse>
{
    private StateDescribeEndpointResponse(string value) : base(value)
    {
    }

    public static readonly StateDescribeEndpointResponse Active = new("ACTIVE");

    public static readonly StateDescribeEndpointResponse Creating = new("CREATING");

    public static readonly StateDescribeEndpointResponse Updating = new("UPDATING");

    public static readonly StateDescribeEndpointResponse Deleting = new("DELETING");

    public static readonly StateDescribeEndpointResponse CreateFailed = new("CREATE_FAILED");

    public static readonly StateDescribeEndpointResponse UpdateFailed = new("UPDATE_FAILED");

    public static readonly StateDescribeEndpointResponse DeleteFailed = new("DELETE_FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onCreateFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onCreateFailed,
        Action onUpdateFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
