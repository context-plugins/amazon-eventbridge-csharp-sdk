using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record PutPartnerEventsResponse
{
    /// <summary>
    /// The number of events from this operation that could not be written to the partner event bus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedEntryCount")]
    public int? FailedEntryCount { get; init; }

    /// <summary>
    /// The results for each event entry the partner submitted in this request. If the event was successfully submitted, the entry has the event ID in it. Otherwise, you can use the error code and error message to identify the problem with the entry. For each record, the index of the response element is the same as the index in the request array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Entries")]
    public IReadOnlyList<PutPartnerEventsResultEntry>? Entries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutPartnerEventsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FailedEntryCount.ValueEquals(other.FailedEntryCount)
            && Entries.ValueEquals(other.Entries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FailedEntryCount);
        hash.AddValue(Entries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
