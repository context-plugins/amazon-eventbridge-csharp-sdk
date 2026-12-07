using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record BatchArrayProperties
{
    /// <summary>
    /// The size of the array, if this is an array batch job. Valid values are integers between 2 and 10,000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Size")]
    public int? Size { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
