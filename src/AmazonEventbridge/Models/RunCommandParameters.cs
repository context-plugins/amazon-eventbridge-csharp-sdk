using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record RunCommandParameters
{
    /// <summary>
    /// Currently, we support including only one RunCommandTarget block, which specifies either an array of InstanceIds or a tag.
    /// </summary>
    [JsonPropertyName("RunCommandTargets")]
    public required IReadOnlyList<RunCommandTarget> RunCommandTargets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunCommandParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RunCommandTargets.ValueEquals(other.RunCommandTargets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RunCommandTargets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
