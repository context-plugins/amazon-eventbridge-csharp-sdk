using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// The state of the connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionState>))]
public sealed class ConnectionState : OpenStringEnum<ConnectionState>
{
    private ConnectionState(string value) : base(value)
    {
    }

    public static readonly ConnectionState Creating = new("CREATING");

    public static readonly ConnectionState Updating = new("UPDATING");

    public static readonly ConnectionState Deleting = new("DELETING");

    public static readonly ConnectionState Authorized = new("AUTHORIZED");

    public static readonly ConnectionState Deauthorized = new("DEAUTHORIZED");

    public static readonly ConnectionState Authorizing = new("AUTHORIZING");

    public static readonly ConnectionState Deauthorizing = new("DEAUTHORIZING");

    public static readonly ConnectionState Active = new("ACTIVE");

    public static readonly ConnectionState FailedConnectivity = new("FAILED_CONNECTIVITY");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onAuthorized,
        Func<TResult> onDeauthorized,
        Func<TResult> onAuthorizing,
        Func<TResult> onDeauthorizing,
        Func<TResult> onActive,
        Func<TResult> onFailedConnectivity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Authorized => onAuthorized(),
            _ when this == Deauthorized => onDeauthorized(),
            _ when this == Authorizing => onAuthorizing(),
            _ when this == Deauthorizing => onDeauthorizing(),
            _ when this == Active => onActive(),
            _ when this == FailedConnectivity => onFailedConnectivity(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onUpdating,
        Action onDeleting,
        Action onAuthorized,
        Action onDeauthorized,
        Action onAuthorizing,
        Action onDeauthorizing,
        Action onActive,
        Action onFailedConnectivity,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Authorized) onAuthorized();
        else if (this == Deauthorized) onDeauthorized();
        else if (this == Authorizing) onAuthorizing();
        else if (this == Deauthorizing) onDeauthorizing();
        else if (this == Active) onActive();
        else if (this == FailedConnectivity) onFailedConnectivity();
        else otherwise(Value);
    }
}
