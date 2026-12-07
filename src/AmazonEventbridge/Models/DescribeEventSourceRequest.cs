using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record DescribeEventSourceRequest
{
    /// <summary>
    /// The name of the partner event source to display the details of.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
