using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record UpdateConnectionApiKeyAuthRequestParameters
{
    /// <summary>
    /// The name of the API key to use for authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiKeyName")]
    public string? ApiKeyName { get; init; }

    /// <summary>
    /// The value associated with the API key to use for authorization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiKeyValue")]
    public string? ApiKeyValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
