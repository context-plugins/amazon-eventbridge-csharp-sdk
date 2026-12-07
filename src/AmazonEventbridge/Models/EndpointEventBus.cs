using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record EndpointEventBus
{
    /// <summary>
    /// The ARN of the event bus the endpoint is associated with.
    /// </summary>
    [JsonPropertyName("EventBusArn")]
    public required string EventBusArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
