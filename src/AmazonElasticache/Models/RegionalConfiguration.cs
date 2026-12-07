using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record RegionalConfiguration
{
    /// <summary>
    /// The name of the secondary cluster
    /// </summary>
    [JsonPropertyName("ReplicationGroupId")]
    public required string ReplicationGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon region where the cluster is stored
    /// </summary>
    [JsonPropertyName("ReplicationGroupRegion")]
    public required string ReplicationGroupRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of PreferredAvailabilityZones objects that specifies the configuration of a node group in the resharded cluster.
    /// </summary>
    [JsonPropertyName("ReshardingConfiguration")]
    public required IReadOnlyList<ReshardingConfiguration> ReshardingConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegionalConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && ReplicationGroupRegion.ValueEquals(other.ReplicationGroupRegion)
            && ReshardingConfiguration.ValueEquals(other.ReshardingConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationGroupId);
        hash.AddValue(ReplicationGroupRegion);
        hash.AddValue(ReshardingConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
