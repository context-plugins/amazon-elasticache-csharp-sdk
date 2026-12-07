using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ConfigureShard
{
    /// <summary>
    /// The 4-digit id for the node group you are configuring. For Valkey or Redis OSS (cluster mode disabled) replication groups, the node group id is always 0001. To find a Valkey or Redis OSS (cluster mode enabled)'s node group's (shard's) id, see Finding a Shard's Id.
    /// </summary>
    [JsonPropertyName("NodeGroupId")]
    public required string NodeGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of replicas you want in this node group at the end of this operation. The maximum value for NewReplicaCount is 5. The minimum value depends upon the type of Valkey or Redis OSS replication group you are working with. The minimum number of replicas in a shard or replication group is: Valkey or Redis OSS (cluster mode disabled) If Multi-AZ: 1 If Multi-AZ: 0 Valkey or Redis OSS (cluster mode enabled): 0 (though you will not be able to failover to a replica if your primary node fails)
    /// </summary>
    [JsonPropertyName("NewReplicaCount")]
    public required int NewReplicaCount { get; init; }

    /// <summary>
    /// A list of PreferredAvailabilityZone strings that specify which availability zones the replication group's nodes are to be in. The nummber of PreferredAvailabilityZone values must equal the value of NewReplicaCount plus 1 to account for the primary node. If this member of ReplicaConfiguration is omitted, ElastiCache selects the availability zone for each of the replicas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredAvailabilityZones")]
    public IReadOnlyList<string>? PreferredAvailabilityZones { get; init; }

    /// <summary>
    /// The outpost ARNs in which the cache cluster is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredOutpostArns")]
    public IReadOnlyList<string>? PreferredOutpostArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfigureShard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodeGroupId.ValueEquals(other.NodeGroupId)
            && NewReplicaCount.ValueEquals(other.NewReplicaCount)
            && PreferredAvailabilityZones.ValueEquals(other.PreferredAvailabilityZones)
            && PreferredOutpostArns.ValueEquals(other.PreferredOutpostArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodeGroupId);
        hash.AddValue(NewReplicaCount);
        hash.AddValue(PreferredAvailabilityZones);
        hash.AddValue(PreferredOutpostArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
