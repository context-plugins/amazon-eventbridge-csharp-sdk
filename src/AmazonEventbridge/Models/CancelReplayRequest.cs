using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record CancelReplayRequest
{
    /// <summary>
    /// The name of the replay to cancel.
    /// </summary>
    [JsonPropertyName("ReplayName")]
    public required string ReplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
