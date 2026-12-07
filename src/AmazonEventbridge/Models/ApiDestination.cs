using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record ApiDestination
{
    /// <summary>
    /// The ARN of the API destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiDestinationArn")]
    public string? ApiDestinationArn { get; init; }

    /// <summary>
    /// The name of the API destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The state of the API destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiDestinationState")]
    public ApiDestinationState? ApiDestinationState { get; init; }

    /// <summary>
    /// The ARN of the connection specified for the API destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionArn")]
    public string? ConnectionArn { get; init; }

    /// <summary>
    /// The URL to the endpoint for the API destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvocationEndpoint")]
    public string? InvocationEndpoint { get; init; }

    /// <summary>
    /// The method to use to connect to the HTTP endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpMethod")]
    public HttpMethodEnum? HttpMethod { get; init; }

    /// <summary>
    /// The maximum number of invocations per second to send to the HTTP endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvocationRateLimitPerSecond")]
    public int? InvocationRateLimitPerSecond { get; init; }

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
