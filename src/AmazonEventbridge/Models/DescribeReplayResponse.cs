using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record DescribeReplayResponse
{
    /// <summary>
    /// The name of the replay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplayName")]
    public string? ReplayName { get; init; }

    /// <summary>
    /// The ARN of the replay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplayArn")]
    public string? ReplayArn { get; init; }

    /// <summary>
    /// The description of the replay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current state of the replay.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonEventBridgeReplayApi? State { get; init; }

    /// <summary>
    /// The reason that the replay is in the current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// The ARN of the archive events were replayed from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventSourceArn")]
    public string? EventSourceArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public ReplayDestination? Destination { get; init; }

    /// <summary>
    /// The time stamp of the first event that was last replayed from the archive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventStartTime")]
    public DateTimeOffset? EventStartTime { get; init; }

    /// <summary>
    /// The time stamp for the last event that was replayed from the archive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventEndTime")]
    public DateTimeOffset? EventEndTime { get; init; }

    /// <summary>
    /// The time that the event was last replayed.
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
    /// A time stamp for the time that the replay stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplayEndTime")]
    public DateTimeOffset? ReplayEndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
