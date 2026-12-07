using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record CreateConnectionOAuthClientRequestParameters
{
    /// <summary>
    /// The client ID to use for OAuth authorization for the connection.
    /// </summary>
    [JsonPropertyName("ClientID")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client secret associated with the client ID to use for OAuth authorization for the connection.
    /// </summary>
    [JsonPropertyName("ClientSecret")]
    public required string ClientSecret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
