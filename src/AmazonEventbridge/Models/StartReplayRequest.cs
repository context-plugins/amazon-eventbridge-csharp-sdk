using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record StartReplayRequest
{
    /// <summary>
    /// The name of the replay to start.
    /// </summary>
    [JsonPropertyName("ReplayName")]
    public required string ReplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the replay to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of the archive to replay events from.
    /// </summary>
    [JsonPropertyName("EventSourceArn")]
    public required string EventSourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A time stamp for the time to start replaying events. Only events that occurred between the EventStartTime and EventEndTime are replayed.
    /// </summary>
    [JsonPropertyName("EventStartTime")]
    public required DateTimeOffset EventStartTime { get; init; }

    /// <summary>
    /// A time stamp for the time to stop replaying events. Only events that occurred between the EventStartTime and EventEndTime are replayed.
    /// </summary>
    [JsonPropertyName("EventEndTime")]
    public required DateTimeOffset EventEndTime { get; init; }

    [JsonPropertyName("Destination")]
    public required ReplayDestination Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
