using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record Primary
{
    /// <summary>
    /// The ARN of the health check used by the endpoint to determine whether failover is triggered.
    /// </summary>
    [JsonPropertyName("HealthCheck")]
    public required string HealthCheck
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
