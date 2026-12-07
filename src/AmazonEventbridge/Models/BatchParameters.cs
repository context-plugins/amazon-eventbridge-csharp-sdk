using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record BatchParameters
{
    /// <summary>
    /// The ARN or name of the job definition to use if the event target is an Batch job. This job definition must already exist.
    /// </summary>
    [JsonPropertyName("JobDefinition")]
    public required string JobDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name to use for this execution of the job, if the target is an Batch job.
    /// </summary>
    [JsonPropertyName("JobName")]
    public required string JobName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArrayProperties")]
    public BatchArrayProperties? ArrayProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RetryStrategy")]
    public BatchRetryStrategy? RetryStrategy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
