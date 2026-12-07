using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record CreateConnectionApiKeyAuthRequestParameters
{
    /// <summary>
    /// The name of the API key to use for authorization.
    /// </summary>
    [JsonPropertyName("ApiKeyName")]
    public required string ApiKeyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value for the API key to use for authorization.
    /// </summary>
    [JsonPropertyName("ApiKeyValue")]
    public required string ApiKeyValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
