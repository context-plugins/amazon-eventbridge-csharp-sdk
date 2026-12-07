using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record CreateConnectionRequest
{
    /// <summary>
    /// The name for the connection to create.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the connection to create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of authorization to use for the connection. OAUTH tokens are refreshed when a 401 or 407 response is returned.
    /// </summary>
    [JsonPropertyName("AuthorizationType")]
    public required AuthorizationTypeCreateConnectionRequest AuthorizationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("AuthParameters")]
    public required CreateConnectionAuthRequestParameters AuthParameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvocationConnectivityParameters")]
    public ConnectivityResourceParameters? InvocationConnectivityParameters { get; init; }

    /// <summary>
    /// The identifier of the KMS customer managed key for EventBridge to use, if you choose to use a customer managed key to encrypt this connection. The identifier can be the key Amazon Resource Name (ARN), KeyId, key alias, or key alias ARN. If you do not specify a customer managed key identifier, EventBridge uses an Amazon Web Services owned key to encrypt the connection. For more information, see Identify and view keys in the Key Management Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyIdentifier")]
    public string? KmsKeyIdentifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
