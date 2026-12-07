using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record DescribeArchiveRequest
{
    /// <summary>
    /// The name of the archive to retrieve.
    /// </summary>
    [JsonPropertyName("ArchiveName")]
    public required string ArchiveName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
