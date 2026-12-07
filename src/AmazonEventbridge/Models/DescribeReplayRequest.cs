using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record DescribeReplayRequest
{
    /// <summary>
    /// The name of the replay to retrieve.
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
