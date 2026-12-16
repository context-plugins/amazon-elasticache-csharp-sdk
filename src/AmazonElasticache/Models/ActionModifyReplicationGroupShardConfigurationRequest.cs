using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionModifyReplicationGroupShardConfigurationRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "ModifyReplicationGroupShardConfiguration";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The name of the Valkey or Redis OSS (cluster mode enabled) cluster (replication group) on which the shards are to be configured.
    /// </summary>
    [JsonPropertyName("ReplicationGroupId")]
    public required string ReplicationGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of node groups (shards) that results from the modification of the shard configuration.
    /// </summary>
    [JsonPropertyName("NodeGroupCount")]
    public required int NodeGroupCount { get; init; }

    /// <summary>
    /// Indicates that the shard reconfiguration process begins immediately. At present, the only permitted value for this parameter is true. Value: true
    /// </summary>
    [JsonPropertyName("ApplyImmediately")]
    public required bool ApplyImmediately { get; init; }

    /// <summary>
    /// Specifies the preferred availability zones for each node group in the cluster. If the value of NodeGroupCount is greater than the current number of node groups (shards), you can use this parameter to specify the preferred availability zones of the cluster's shards. If you omit this parameter ElastiCache selects availability zones for you. You can specify this parameter only if the value of NodeGroupCount is greater than the current number of node groups (shards).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReshardingConfiguration")]
    public IReadOnlyList<ReshardingConfiguration>? ReshardingConfiguration { get; init; }

    /// <summary>
    /// If the value of NodeGroupCount is less than the current number of node groups (shards), then either NodeGroupsToRemove or NodeGroupsToRetain is required. NodeGroupsToRemove is a list of NodeGroupIds to remove from the cluster. ElastiCache will attempt to remove all node groups listed by NodeGroupsToRemove from the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupsToRemove")]
    public IReadOnlyList<string>? NodeGroupsToRemove { get; init; }

    /// <summary>
    /// If the value of NodeGroupCount is less than the current number of node groups (shards), then either NodeGroupsToRemove or NodeGroupsToRetain is required. NodeGroupsToRetain is a list of NodeGroupIds to retain in the cluster. ElastiCache will attempt to remove all node groups except those listed by NodeGroupsToRetain from the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupsToRetain")]
    public IReadOnlyList<string>? NodeGroupsToRetain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyReplicationGroupShardConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && NodeGroupCount.ValueEquals(other.NodeGroupCount)
            && ApplyImmediately.ValueEquals(other.ApplyImmediately)
            && ReshardingConfiguration.ValueEquals(other.ReshardingConfiguration)
            && NodeGroupsToRemove.ValueEquals(other.NodeGroupsToRemove)
            && NodeGroupsToRetain.ValueEquals(other.NodeGroupsToRetain)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ReplicationGroupId);
        hash.AddValue(NodeGroupCount);
        hash.AddValue(ApplyImmediately);
        hash.AddValue(ReshardingConfiguration);
        hash.AddValue(NodeGroupsToRemove);
        hash.AddValue(NodeGroupsToRetain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
