using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record RemovePermissionRequest
{
    /// <summary>
    /// The statement ID corresponding to the account that is no longer allowed to put events to the default event bus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatementId")]
    public string? StatementId { get; init; }

    /// <summary>
    /// Specifies whether to remove all permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveAllPermissions")]
    public bool? RemoveAllPermissions { get; init; }

    /// <summary>
    /// The name of the event bus to revoke permissions for. If you omit this, the default event bus is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBusName")]
    public string? EventBusName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
