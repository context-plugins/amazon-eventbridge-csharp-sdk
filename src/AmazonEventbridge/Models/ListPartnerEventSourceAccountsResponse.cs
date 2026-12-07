using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record ListPartnerEventSourceAccountsResponse
{
    /// <summary>
    /// The list of partner event sources returned by the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PartnerEventSourceAccounts")]
    public IReadOnlyList<PartnerEventSourceAccount>? PartnerEventSourceAccounts { get; init; }

    /// <summary>
    /// A token indicating there are more results available. If there are no more results, no token is included in the response. The value of nextToken is a unique pagination token for each page. To retrieve the next page of results, make the call again using the returned token. Keep all other arguments unchanged. Using an expired pagination token results in an HTTP 400 InvalidToken error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListPartnerEventSourceAccountsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PartnerEventSourceAccounts.ValueEquals(other.PartnerEventSourceAccounts)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PartnerEventSourceAccounts);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
