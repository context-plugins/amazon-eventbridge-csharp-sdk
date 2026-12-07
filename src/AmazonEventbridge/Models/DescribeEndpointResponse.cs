using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record DescribeEndpointResponse
{
    /// <summary>
    /// The name of the endpoint you asked for information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the endpoint you asked for information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of the endpoint you asked for information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoutingConfig")]
    public RoutingConfig? RoutingConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationConfig")]
    public ReplicationConfig? ReplicationConfig { get; init; }

    /// <summary>
    /// The event buses being used by the endpoint you asked for information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBuses")]
    public IReadOnlyList<EndpointEventBus>? EventBuses { get; init; }

    /// <summary>
    /// The ARN of the role used by the endpoint you asked for information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The ID of the endpoint you asked for information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointId")]
    public string? EndpointId { get; init; }

    /// <summary>
    /// The URL of the endpoint you asked for information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointUrl")]
    public string? EndpointUrl { get; init; }

    /// <summary>
    /// The current state of the endpoint you asked for information about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateDescribeEndpointResponse? State { get; init; }

    /// <summary>
    /// The reason the endpoint you asked for information about is in its current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// The time the endpoint you asked for information about was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The last time the endpoint you asked for information about was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEndpointResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Arn.ValueEquals(other.Arn)
            && RoutingConfig.ValueEquals(other.RoutingConfig)
            && ReplicationConfig.ValueEquals(other.ReplicationConfig)
            && EventBuses.ValueEquals(other.EventBuses)
            && RoleArn.ValueEquals(other.RoleArn)
            && EndpointId.ValueEquals(other.EndpointId)
            && EndpointUrl.ValueEquals(other.EndpointUrl)
            && State.ValueEquals(other.State)
            && StateReason.ValueEquals(other.StateReason)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Arn);
        hash.AddValue(RoutingConfig);
        hash.AddValue(ReplicationConfig);
        hash.AddValue(EventBuses);
        hash.AddValue(RoleArn);
        hash.AddValue(EndpointId);
        hash.AddValue(EndpointUrl);
        hash.AddValue(State);
        hash.AddValue(StateReason);
        hash.AddValue(CreationTime);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
