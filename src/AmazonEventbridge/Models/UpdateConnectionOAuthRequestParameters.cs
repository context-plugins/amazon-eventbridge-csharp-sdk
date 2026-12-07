using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record UpdateConnectionOAuthRequestParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientParameters")]
    public UpdateConnectionOAuthClientRequestParameters? ClientParameters { get; init; }

    /// <summary>
    /// The URL to the authorization endpoint when OAuth is specified as the authorization type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthorizationEndpoint")]
    public string? AuthorizationEndpoint { get; init; }

    /// <summary>
    /// The method used to connect to the HTTP endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HttpMethod")]
    public HttpMethodAmazonEventBridgeConnectionApi? HttpMethod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OAuthHttpParameters")]
    public ConnectionHttpParameters? OAuthHttpParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
