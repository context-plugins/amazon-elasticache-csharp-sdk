using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionDecreaseNodeGroupsInGlobalReplicationGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "DecreaseNodeGroupsInGlobalReplicationGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The name of the Global datastore
    /// </summary>
    [JsonPropertyName("GlobalReplicationGroupId")]
    public required string GlobalReplicationGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of node groups (shards) that results from the modification of the shard configuration
    /// </summary>
    [JsonPropertyName("NodeGroupCount")]
    public required int NodeGroupCount { get; init; }

    /// <summary>
    /// If the value of NodeGroupCount is less than the current number of node groups (shards), then either NodeGroupsToRemove or NodeGroupsToRetain is required. GlobalNodeGroupsToRemove is a list of NodeGroupIds to remove from the cluster. ElastiCache will attempt to remove all node groups listed by GlobalNodeGroupsToRemove from the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalNodeGroupsToRemove")]
    public IReadOnlyList<string>? GlobalNodeGroupsToRemove { get; init; }

    /// <summary>
    /// If the value of NodeGroupCount is less than the current number of node groups (shards), then either NodeGroupsToRemove or NodeGroupsToRetain is required. GlobalNodeGroupsToRetain is a list of NodeGroupIds to retain from the cluster. ElastiCache will attempt to retain all node groups listed by GlobalNodeGroupsToRetain from the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalNodeGroupsToRetain")]
    public IReadOnlyList<string>? GlobalNodeGroupsToRetain { get; init; }

    /// <summary>
    /// Indicates that the shard reconfiguration process begins immediately. At present, the only permitted value for this parameter is true.
    /// </summary>
    [JsonPropertyName("ApplyImmediately")]
    public required bool ApplyImmediately { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDecreaseNodeGroupsInGlobalReplicationGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && GlobalReplicationGroupId.ValueEquals(other.GlobalReplicationGroupId)
            && NodeGroupCount.ValueEquals(other.NodeGroupCount)
            && GlobalNodeGroupsToRemove.ValueEquals(other.GlobalNodeGroupsToRemove)
            && GlobalNodeGroupsToRetain.ValueEquals(other.GlobalNodeGroupsToRetain)
            && ApplyImmediately.ValueEquals(other.ApplyImmediately)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(GlobalReplicationGroupId);
        hash.AddValue(NodeGroupCount);
        hash.AddValue(GlobalNodeGroupsToRemove);
        hash.AddValue(GlobalNodeGroupsToRetain);
        hash.AddValue(ApplyImmediately);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
