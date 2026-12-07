using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record NodeGroupConfiguration
{
    /// <summary>
    /// Either the ElastiCache supplied 4-digit id or a user supplied id for the node group these configuration values apply to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupId")]
    public string? NodeGroupId { get; init; }

    /// <summary>
    /// A string that specifies the keyspace for a particular node group. Keyspaces range from 0 to 16,383. The string is in the format startkey-endkey. Example: "0-3999"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Slots")]
    public string? Slots { get; init; }

    /// <summary>
    /// The number of read replica nodes in this node group (shard).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaCount")]
    public int? ReplicaCount { get; init; }

    /// <summary>
    /// The Availability Zone where the primary node of this node group (shard) is launched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryAvailabilityZone")]
    public string? PrimaryAvailabilityZone { get; init; }

    /// <summary>
    /// A list of Availability Zones to be used for the read replicas. The number of Availability Zones in this list must match the value of ReplicaCount or ReplicasPerNodeGroup if not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaAvailabilityZones")]
    public IReadOnlyList<string>? ReplicaAvailabilityZones { get; init; }

    /// <summary>
    /// The outpost ARN of the primary node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryOutpostArn")]
    public string? PrimaryOutpostArn { get; init; }

    /// <summary>
    /// The outpost ARN of the node replicas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicaOutpostArns")]
    public IReadOnlyList<string>? ReplicaOutpostArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NodeGroupConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodeGroupId.ValueEquals(other.NodeGroupId)
            && Slots.ValueEquals(other.Slots)
            && ReplicaCount.ValueEquals(other.ReplicaCount)
            && PrimaryAvailabilityZone.ValueEquals(other.PrimaryAvailabilityZone)
            && ReplicaAvailabilityZones.ValueEquals(other.ReplicaAvailabilityZones)
            && PrimaryOutpostArn.ValueEquals(other.PrimaryOutpostArn)
            && ReplicaOutpostArns.ValueEquals(other.ReplicaOutpostArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodeGroupId);
        hash.AddValue(Slots);
        hash.AddValue(ReplicaCount);
        hash.AddValue(PrimaryAvailabilityZone);
        hash.AddValue(ReplicaAvailabilityZones);
        hash.AddValue(PrimaryOutpostArn);
        hash.AddValue(ReplicaOutpostArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
