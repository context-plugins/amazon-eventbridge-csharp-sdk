using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;
using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Models;

public record UpdateEndpointResponse
{
    /// <summary>
    /// The name of the endpoint you updated in this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The ARN of the endpoint you updated in this request.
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
    /// The event buses used for replication for the endpoint you updated in this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBuses")]
    public IReadOnlyList<EndpointEventBus>? EventBuses { get; init; }

    /// <summary>
    /// The ARN of the role used by event replication for the endpoint you updated in this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The ID of the endpoint you updated in this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointId")]
    public string? EndpointId { get; init; }

    /// <summary>
    /// The URL of the endpoint you updated in this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointUrl")]
    public string? EndpointUrl { get; init; }

    /// <summary>
    /// The state of the endpoint you updated in this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateUpdateEndpointResponse? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateEndpointResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && RoutingConfig.ValueEquals(other.RoutingConfig)
            && ReplicationConfig.ValueEquals(other.ReplicationConfig)
            && EventBuses.ValueEquals(other.EventBuses)
            && RoleArn.ValueEquals(other.RoleArn)
            && EndpointId.ValueEquals(other.EndpointId)
            && EndpointUrl.ValueEquals(other.EndpointUrl)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(RoutingConfig);
        hash.AddValue(ReplicationConfig);
        hash.AddValue(EventBuses);
        hash.AddValue(RoleArn);
        hash.AddValue(EndpointId);
        hash.AddValue(EndpointUrl);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
