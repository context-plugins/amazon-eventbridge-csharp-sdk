using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record Endpoint
{
    /// <summary>
    /// The name of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of the endpoint.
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
    /// The event buses being used by the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBuses")]
    public IReadOnlyList<EndpointEventBus>? EventBuses { get; init; }

    /// <summary>
    /// The ARN of the role used by event replication for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The URL subdomain of the endpoint. For example, if the URL for Endpoint is https://abcde.veo.endpoints.event.amazonaws.com, then the EndpointId is abcde.veo.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointId")]
    public string? EndpointId { get; init; }

    /// <summary>
    /// The URL of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointUrl")]
    public string? EndpointUrl { get; init; }

    /// <summary>
    /// The current state of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateEndpoint? State { get; init; }

    /// <summary>
    /// The reason the endpoint is in its current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public string? StateReason { get; init; }

    /// <summary>
    /// The time the endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The last time the endpoint was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Endpoint? other)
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
