using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record PutEventsRequest
{
    /// <summary>
    /// The entry that defines an event in your system. You can specify several parameters for the entry such as the source and type of the event, resources associated with the event, and so on.
    /// </summary>
    [JsonPropertyName("Entries")]
    public required IReadOnlyList<PutEventsRequestEntry> Entries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL subdomain of the endpoint. For example, if the URL for Endpoint is https://abcde.veo.endpoints.event.amazonaws.com, then the EndpointId is abcde.veo. When using Java, you must include auth-crt on the class path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointId")]
    public string? EndpointId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutEventsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Entries.ValueEquals(other.Entries)
            && EndpointId.ValueEquals(other.EndpointId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Entries);
        hash.AddValue(EndpointId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
