using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record RemoveTargetsResponse
{
    /// <summary>
    /// The number of failed entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedEntryCount")]
    public int? FailedEntryCount { get; init; }

    /// <summary>
    /// The failed target entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedEntries")]
    public IReadOnlyList<RemoveTargetsResultEntry>? FailedEntries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RemoveTargetsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FailedEntryCount.ValueEquals(other.FailedEntryCount)
            && FailedEntries.ValueEquals(other.FailedEntries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FailedEntryCount);
        hash.AddValue(FailedEntries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
