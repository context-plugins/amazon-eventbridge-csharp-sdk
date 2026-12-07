using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record CreateApiDestinationRequest
{
    /// <summary>
    /// The name for the API destination to create.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the API destination to create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of the connection to use for the API destination. The destination endpoint must support the authorization type specified for the connection.
    /// </summary>
    [JsonPropertyName("ConnectionArn")]
    public required string ConnectionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL to the HTTP invocation endpoint for the API destination.
    /// </summary>
    [JsonPropertyName("InvocationEndpoint")]
    public required string InvocationEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The method to use for the request to the HTTP invocation endpoint.
    /// </summary>
    [JsonPropertyName("HttpMethod")]
    public required HttpMethodCreateApiDestinationRequest HttpMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of requests per second to send to the HTTP invocation endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvocationRateLimitPerSecond")]
    public int? InvocationRateLimitPerSecond { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
