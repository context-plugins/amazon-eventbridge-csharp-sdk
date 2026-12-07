using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record CreateConnectionOAuthRequestParameters
{
    [JsonPropertyName("ClientParameters")]
    public required CreateConnectionOAuthClientRequestParameters ClientParameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL to the authorization endpoint when OAuth is specified as the authorization type.
    /// </summary>
    [JsonPropertyName("AuthorizationEndpoint")]
    public required string AuthorizationEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The method to use for the authorization request.
    /// </summary>
    [JsonPropertyName("HttpMethod")]
    public required HttpMethodCreateConnectionOAuthRequestParameters HttpMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OAuthHttpParameters")]
    public ConnectionHttpParameters? OAuthHttpParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
