using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record UpdateApiDestinationResponse
{
    /// <summary>
    /// The ARN of the API destination that was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiDestinationArn")]
    public string? ApiDestinationArn { get; init; }

    /// <summary>
    /// The state of the API destination that was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiDestinationState")]
    public ApiDestinationStateUpdateApiDestinationResponse? ApiDestinationState { get; init; }

    /// <summary>
    /// A time stamp for the time that the API destination was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// A time stamp for the time that the API destination was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
