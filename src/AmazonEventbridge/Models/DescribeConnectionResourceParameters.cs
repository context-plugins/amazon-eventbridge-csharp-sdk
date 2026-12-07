using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record DescribeConnectionResourceParameters
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource configuration for the private API.
    /// </summary>
    [JsonPropertyName("ResourceConfigurationArn")]
    public required string ResourceConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// For connections to private APIs, the Amazon Resource Name (ARN) of the resource association EventBridge created between the connection and the private API's resource configuration. For more information, see Managing service network resource associations for connections in the Amazon EventBridge User Guide .
    /// </summary>
    [JsonPropertyName("ResourceAssociationArn")]
    public required string ResourceAssociationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
