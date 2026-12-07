using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record Replay
{
    /// <summary>
    /// The name of the replay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplayName")]
    public string? ReplayName { get; init; }

    /// <summary>
    /// The ARN of the archive to replay event from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSourceArn")]
    public string? EventSourceArn { get; init; }

    /// <summary>
    /// The current state of the replay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonEventBridgeReplayApi? State { get; init; }

    /// <summary>
    /// A description of why the replay is in the current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// A time stamp for the time to start replaying events. This is determined by the time in the event as described in Time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventStartTime")]
    public DateTimeOffset? EventStartTime { get; init; }

    /// <summary>
    /// A time stamp for the time to start replaying events. Any event with a creation time prior to the EventEndTime specified is replayed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventEndTime")]
    public DateTimeOffset? EventEndTime { get; init; }

    /// <summary>
    /// A time stamp for the time that the last event was replayed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventLastReplayedTime")]
    public DateTimeOffset? EventLastReplayedTime { get; init; }

    /// <summary>
    /// A time stamp for the time that the replay started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplayStartTime")]
    public DateTimeOffset? ReplayStartTime { get; init; }

    /// <summary>
    /// A time stamp for the time that the replay completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplayEndTime")]
    public DateTimeOffset? ReplayEndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
