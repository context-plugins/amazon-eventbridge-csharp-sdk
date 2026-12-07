using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record ConnectionHttpParameters
{
    /// <summary>
    /// Any additional header parameters for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HeaderParameters")]
    public IReadOnlyList<ConnectionHeaderParameter>? HeaderParameters { get; init; }

    /// <summary>
    /// Any additional query string parameters for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStringParameters")]
    public IReadOnlyList<ConnectionQueryStringParameter>? QueryStringParameters { get; init; }

    /// <summary>
    /// Any additional body string parameters for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BodyParameters")]
    public IReadOnlyList<ConnectionBodyParameter>? BodyParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectionHttpParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HeaderParameters.ValueEquals(other.HeaderParameters)
            && QueryStringParameters.ValueEquals(other.QueryStringParameters)
            && BodyParameters.ValueEquals(other.BodyParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HeaderParameters);
        hash.AddValue(QueryStringParameters);
        hash.AddValue(BodyParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
