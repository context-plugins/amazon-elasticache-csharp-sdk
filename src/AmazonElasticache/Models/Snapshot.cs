using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record Snapshot
{
    /// <summary>
    /// The name of a snapshot. For an automatic snapshot, the name is system-generated. For a manual snapshot, this is the user-provided name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotName")]
    public string? SnapshotName { get; init; }

    /// <summary>
    /// The unique identifier of the source replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupId")]
    public string? ReplicationGroupId { get; init; }

    /// <summary>
    /// A description of the source replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupDescription")]
    public string? ReplicationGroupDescription { get; init; }

    /// <summary>
    /// The user-supplied identifier of the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterId")]
    public string? CacheClusterId { get; init; }

    /// <summary>
    /// The status of the snapshot. Valid values: creating | available | restoring | copying | deleting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotStatus")]
    public string? SnapshotStatus { get; init; }

    /// <summary>
    /// Indicates whether the snapshot is from an automatic backup (automated) or was created manually (manual).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotSource")]
    public string? SnapshotSource { get; init; }

    /// <summary>
    /// The name of the compute and memory capacity node type for the source cluster. The following node types are supported by ElastiCache. Generally speaking, the current generation types provide more memory and computational power at lower cost when compared to their equivalent previous generation counterparts. General purpose: Current generation: M7g node types: cache.m7g.large, cache.m7g.xlarge, cache.m7g.2xlarge, cache.m7g.4xlarge, cache.m7g.8xlarge, cache.m7g.12xlarge, cache.m7g.16xlarge For region availability, see Supported Node Types M6g node types (available only for Redis OSS engine versio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// The name of the cache engine (memcached or redis) used by the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The version of the cache engine version that is used by the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The number of cache nodes in the source cluster. For clusters running Valkey or Redis OSS, this value must be 1. For clusters running Memcached, this value must be between 1 and 40.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumCacheNodes")]
    public int? NumCacheNodes { get; init; }

    /// <summary>
    /// The name of the Availability Zone in which the source cluster is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredAvailabilityZone")]
    public string? PreferredAvailabilityZone { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the preferred outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredOutpostArn")]
    public string? PreferredOutpostArn { get; init; }

    /// <summary>
    /// The date and time when the source cluster was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterCreateTime")]
    public DateTimeOffset? CacheClusterCreateTime { get; init; }

    /// <summary>
    /// Specifies the weekly time range during which maintenance on the cluster is performed. It is specified as a range in the format ddd:hh24:mi-ddd:hh24:mi (24H Clock UTC). The minimum maintenance window is a 60 minute period. Valid values for ddd are: sun mon tue wed thu fri sat Example: sun:23:00-mon:01:30
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the topic used by the source cluster for publishing notifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicArn")]
    public string? TopicArn { get; init; }

    /// <summary>
    /// The port number used by each cache nodes in the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The cache parameter group that is associated with the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheParameterGroupName")]
    public string? CacheParameterGroupName { get; init; }

    /// <summary>
    /// The name of the cache subnet group associated with the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSubnetGroupName")]
    public string? CacheSubnetGroupName { get; init; }

    /// <summary>
    /// The Amazon Virtual Private Cloud identifier (VPC ID) of the cache subnet group for the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// If you are running Valkey 7.2 and above or Redis OSS engine version 6.0 and above, set this parameter to yes if you want to opt-in to the next auto minor version upgrade campaign. This parameter is disabled for previous versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// For an automatic snapshot, the number of days for which ElastiCache retains the snapshot before deleting it. For manual snapshots, this field reflects the SnapshotRetentionLimit for the source cluster when the snapshot was created. This field is otherwise ignored: Manual snapshots do not expire, and can only be deleted using the DeleteSnapshot operation. Important If the value of SnapshotRetentionLimit is set to zero (0), backups are turned off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotRetentionLimit")]
    public int? SnapshotRetentionLimit { get; init; }

    /// <summary>
    /// The daily time range during which ElastiCache takes daily snapshots of the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotWindow")]
    public string? SnapshotWindow { get; init; }

    /// <summary>
    /// The number of node groups (shards) in this snapshot. When restoring from a snapshot, the number of node groups (shards) in the snapshot and in the restored replication group must be the same.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumNodeGroups")]
    public int? NumNodeGroups { get; init; }

    /// <summary>
    /// Indicates the status of automatic failover for the source Valkey or Redis OSS replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFailover")]
    public AutomaticFailoverSnapshot? AutomaticFailover { get; init; }

    /// <summary>
    /// A list of the cache nodes in the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeSnapshots")]
    public IReadOnlyList<NodeSnapshot>? NodeSnapshots { get; init; }

    /// <summary>
    /// The ID of the KMS key used to encrypt the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ARN")]
    public string? Arn { get; init; }

    /// <summary>
    /// Enables data tiering. Data tiering is only supported for replication groups using the r6gd node type. This parameter must be set to true when using r6gd nodes. For more information, see Data tiering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTiering")]
    public DataTiering? DataTiering { get; init; }

    /// <summary>
    /// The durability setting of the cluster when the snapshot was taken. When restoring from this snapshot, the cluster uses this durability setting unless overridden in the restore request. For more information, see Durability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Durability")]
    public DurabilitySnapshot? Durability { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Snapshot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnapshotName.ValueEquals(other.SnapshotName)
            && ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && ReplicationGroupDescription.ValueEquals(other.ReplicationGroupDescription)
            && CacheClusterId.ValueEquals(other.CacheClusterId)
            && SnapshotStatus.ValueEquals(other.SnapshotStatus)
            && SnapshotSource.ValueEquals(other.SnapshotSource)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && NumCacheNodes.ValueEquals(other.NumCacheNodes)
            && PreferredAvailabilityZone.ValueEquals(other.PreferredAvailabilityZone)
            && PreferredOutpostArn.ValueEquals(other.PreferredOutpostArn)
            && CacheClusterCreateTime.ValueEquals(other.CacheClusterCreateTime)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && TopicArn.ValueEquals(other.TopicArn)
            && Port.ValueEquals(other.Port)
            && CacheParameterGroupName.ValueEquals(other.CacheParameterGroupName)
            && CacheSubnetGroupName.ValueEquals(other.CacheSubnetGroupName)
            && VpcId.ValueEquals(other.VpcId)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && SnapshotRetentionLimit.ValueEquals(other.SnapshotRetentionLimit)
            && SnapshotWindow.ValueEquals(other.SnapshotWindow)
            && NumNodeGroups.ValueEquals(other.NumNodeGroups)
            && AutomaticFailover.ValueEquals(other.AutomaticFailover)
            && NodeSnapshots.ValueEquals(other.NodeSnapshots)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && Arn.ValueEquals(other.Arn)
            && DataTiering.ValueEquals(other.DataTiering)
            && Durability.ValueEquals(other.Durability)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnapshotName);
        hash.AddValue(ReplicationGroupId);
        hash.AddValue(ReplicationGroupDescription);
        hash.AddValue(CacheClusterId);
        hash.AddValue(SnapshotStatus);
        hash.AddValue(SnapshotSource);
        hash.AddValue(CacheNodeType);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(NumCacheNodes);
        hash.AddValue(PreferredAvailabilityZone);
        hash.AddValue(PreferredOutpostArn);
        hash.AddValue(CacheClusterCreateTime);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(TopicArn);
        hash.AddValue(Port);
        hash.AddValue(CacheParameterGroupName);
        hash.AddValue(CacheSubnetGroupName);
        hash.AddValue(VpcId);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(SnapshotRetentionLimit);
        hash.AddValue(SnapshotWindow);
        hash.AddValue(NumNodeGroups);
        hash.AddValue(AutomaticFailover);
        hash.AddValue(NodeSnapshots);
        hash.AddValue(KmsKeyId);
        hash.AddValue(Arn);
        hash.AddValue(DataTiering);
        hash.AddValue(Durability);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
