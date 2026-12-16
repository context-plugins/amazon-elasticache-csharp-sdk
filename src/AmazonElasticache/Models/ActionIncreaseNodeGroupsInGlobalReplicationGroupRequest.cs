using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionIncreaseNodeGroupsInGlobalReplicationGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "IncreaseNodeGroupsInGlobalReplicationGroup";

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
    /// Total number of node groups you want
    /// </summary>
    [JsonPropertyName("NodeGroupCount")]
    public required int NodeGroupCount { get; init; }

    /// <summary>
    /// Describes the replication group IDs, the Amazon regions where they are stored and the shard configuration for each that comprise the Global datastore
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionalConfigurations")]
    public IReadOnlyList<RegionalConfiguration>? RegionalConfigurations { get; init; }

    /// <summary>
    /// Indicates that the process begins immediately. At present, the only permitted value for this parameter is true.
    /// </summary>
    [JsonPropertyName("ApplyImmediately")]
    public required bool ApplyImmediately { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionIncreaseNodeGroupsInGlobalReplicationGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && GlobalReplicationGroupId.ValueEquals(other.GlobalReplicationGroupId)
            && NodeGroupCount.ValueEquals(other.NodeGroupCount)
            && RegionalConfigurations.ValueEquals(other.RegionalConfigurations)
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
        hash.AddValue(RegionalConfigurations);
        hash.AddValue(ApplyImmediately);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
