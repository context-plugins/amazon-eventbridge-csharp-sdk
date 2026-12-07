using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record PutTargetsRequest
{
    /// <summary>
    /// The name of the rule.
    /// </summary>
    [JsonPropertyName("Rule")]
    public required string Rule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name or ARN of the event bus associated with the rule. If you omit this, the default event bus is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBusName")]
    public string? EventBusName { get; init; }

    /// <summary>
    /// The targets to update or add to the rule.
    /// </summary>
    [JsonPropertyName("Targets")]
    public required IReadOnlyList<Target> Targets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutTargetsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rule.ValueEquals(other.Rule)
            && EventBusName.ValueEquals(other.EventBusName)
            && Targets.ValueEquals(other.Targets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rule);
        hash.AddValue(EventBusName);
        hash.AddValue(Targets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
