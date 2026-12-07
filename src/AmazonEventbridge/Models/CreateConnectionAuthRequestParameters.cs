using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record CreateConnectionAuthRequestParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BasicAuthParameters")]
    public CreateConnectionBasicAuthRequestParameters? BasicAuthParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OAuthParameters")]
    public CreateConnectionOAuthRequestParameters? OAuthParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiKeyAuthParameters")]
    public CreateConnectionApiKeyAuthRequestParameters? ApiKeyAuthParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvocationHttpParameters")]
    public ConnectionHttpParameters? InvocationHttpParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectivityParameters")]
    public ConnectivityResourceParameters? ConnectivityParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
