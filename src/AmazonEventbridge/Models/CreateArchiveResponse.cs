using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record CreateArchiveResponse
{
    /// <summary>
    /// The ARN of the archive that was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArchiveArn")]
    public string? ArchiveArn { get; init; }

    /// <summary>
    /// The state of the archive that was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateCreateArchiveResponse? State { get; init; }

    /// <summary>
    /// The reason that the archive is in the state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// The time at which the archive was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
