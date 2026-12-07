using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ReshardingConfiguration
{
    /// <summary>
    /// Either the ElastiCache supplied 4-digit id or a user supplied id for the node group these configuration values apply to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupId")]
    public string? NodeGroupId { get; init; }

    /// <summary>
    /// A list of preferred availability zones for the nodes in this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredAvailabilityZones")]
    public IReadOnlyList<string>? PreferredAvailabilityZones { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReshardingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodeGroupId.ValueEquals(other.NodeGroupId)
            && PreferredAvailabilityZones.ValueEquals(other.PreferredAvailabilityZones)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodeGroupId);
        hash.AddValue(PreferredAvailabilityZones);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
