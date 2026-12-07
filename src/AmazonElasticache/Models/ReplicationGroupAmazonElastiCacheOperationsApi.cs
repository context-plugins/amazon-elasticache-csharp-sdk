using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record ReplicationGroupAmazonElastiCacheOperationsApi
{
    /// <summary>
    /// The identifier for the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupId")]
    public string? ReplicationGroupId { get; init; }

    /// <summary>
    /// The user supplied description of the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalReplicationGroupInfo")]
    public GlobalReplicationGroupInfo? GlobalReplicationGroupInfo { get; init; }

    /// <summary>
    /// The current state of this replication group - creating, available, modifying, deleting, create-failed, snapshotting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingModifiedValues")]
    public ReplicationGroupPendingModifiedValues? PendingModifiedValues { get; init; }

    /// <summary>
    /// The names of all the cache clusters that are part of this replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberClusters")]
    public IReadOnlyList<string>? MemberClusters { get; init; }

    /// <summary>
    /// A list of node groups in this replication group. For Valkey or Redis OSS (cluster mode disabled) replication groups, this is a single-element list. For Valkey or Redis OSS (cluster mode enabled) replication groups, the list contains an entry for each node group (shard).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroups")]
    public IReadOnlyList<NodeGroup>? NodeGroups { get; init; }

    /// <summary>
    /// The cluster ID that is used as the daily snapshot source for the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshottingClusterId")]
    public string? SnapshottingClusterId { get; init; }

    /// <summary>
    /// Indicates the status of automatic failover for this Valkey or Redis OSS replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFailover")]
    public AutomaticFailover? AutomaticFailover { get; init; }

    /// <summary>
    /// A flag indicating if you have Multi-AZ enabled to enhance fault tolerance. For more information, see Minimizing Downtime: Multi-AZ
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZ")]
    public MultiAz? MultiAz { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationEndpoint")]
    public Endpoint? ConfigurationEndpoint { get; init; }

    /// <summary>
    /// The number of days for which ElastiCache retains automatic cluster snapshots before deleting them. For example, if you set SnapshotRetentionLimit to 5, a snapshot that was taken today is retained for 5 days before being deleted. If the value of SnapshotRetentionLimit is set to zero (0), backups are turned off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotRetentionLimit")]
    public int? SnapshotRetentionLimit { get; init; }

    /// <summary>
    /// The daily time range (in UTC) during which ElastiCache begins taking a daily snapshot of your node group (shard). Example: 05:00-09:00 If you do not specify this parameter, ElastiCache automatically chooses an appropriate time range. This parameter is only valid if the Engine parameter is redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotWindow")]
    public string? SnapshotWindow { get; init; }

    /// <summary>
    /// A flag indicating whether or not this replication group is cluster enabled; i.e., whether its data can be partitioned across multiple shards (API/CLI: node groups). Valid values: true | false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterEnabled")]
    public bool? ClusterEnabled { get; init; }

    /// <summary>
    /// The name of the compute and memory capacity node type for each node in the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// A flag that enables using an AuthToken (password) when issuing Valkey or Redis OSS commands. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthTokenEnabled")]
    public bool? AuthTokenEnabled { get; init; }

    /// <summary>
    /// The date the auth token was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthTokenLastModifiedDate")]
    public DateTimeOffset? AuthTokenLastModifiedDate { get; init; }

    /// <summary>
    /// A flag that enables in-transit encryption when set to true. Required: Only available when creating a replication group in an Amazon VPC using Redis OSS version 3.2.6, 4.x or later. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionEnabled")]
    public bool? TransitEncryptionEnabled { get; init; }

    /// <summary>
    /// A flag that enables encryption at-rest on the cluster when set to true. In some cases, encryption at-rest may be enabled even when this value is false. Use StorageEncryptionType to view the effective encryption state of a cluster. You cannot modify the value of AtRestEncryptionEnabled after the cluster is created. Default: true when using Valkey, false when using Redis OSS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AtRestEncryptionEnabled")]
    public bool? AtRestEncryptionEnabled { get; init; }

    /// <summary>
    /// The outpost ARNs of the replication group's member clusters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberClustersOutpostArns")]
    public IReadOnlyList<string>? MemberClustersOutpostArns { get; init; }

    /// <summary>
    /// The ID of the KMS key used to encrypt the disk in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// Indicates the type of encryption for data stored at rest in the replication group. The value is none if at-rest encryption is not enabled, sse-elasticache if an ElastiCache service-managed key is used, or sse-kms if a customer-managed KMS key is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncryptionType")]
    public StorageEncryptionType? StorageEncryptionType { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ARN")]
    public string? Arn { get; init; }

    /// <summary>
    /// The ID of the user group associated to the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupIds")]
    public IReadOnlyList<string>? UserGroupIds { get; init; }

    /// <summary>
    /// Returns the destination, format and type of the logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDeliveryConfigurations")]
    public IReadOnlyList<LogDeliveryConfiguration>? LogDeliveryConfigurations { get; init; }

    /// <summary>
    /// The date and time when the cluster was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupCreateTime")]
    public DateTimeOffset? ReplicationGroupCreateTime { get; init; }

    /// <summary>
    /// Enables data tiering. Data tiering is only supported for replication groups using the r6gd node type. This parameter must be set to true when using r6gd nodes. For more information, see Data tiering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTiering")]
    public DataTiering? DataTiering { get; init; }

    /// <summary>
    /// If you are running Valkey 7.2 and above, or Redis OSS engine version 6.0 and above, set this parameter to yes if you want to opt-in to the next auto minor version upgrade campaign. This parameter is disabled for previous versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// Must be either ipv4 | ipv6 | dual_stack. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 or Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeReplicationGroup? NetworkType { get; init; }

    /// <summary>
    /// The network type you choose when modifying a cluster, either ipv4 | ipv6. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 or Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpDiscovery")]
    public IpDiscoveryVariantTtumqa? IpDiscovery { get; init; }

    /// <summary>
    /// A setting that allows you to migrate your clients to use in-transit encryption, with no downtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionMode")]
    public TransitEncryptionMode? TransitEncryptionMode { get; init; }

    /// <summary>
    /// Enabled or Disabled. To modify cluster mode from Disabled to Enabled, you must first set the cluster mode to Compatible. Compatible mode allows your Valkey or Redis OSS clients to connect using both cluster mode enabled and cluster mode disabled. After you migrate all Valkey or Redis OSS clients to use cluster mode enabled, you can then complete cluster mode configuration and set the cluster mode to Enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterMode")]
    public ClusterMode? ClusterMode { get; init; }

    /// <summary>
    /// The engine used in a replication group. The options are valkey, memcached or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The durability setting of the replication group. For more information, see Durability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Durability")]
    public DurabilityReplicationGroup? Durability { get; init; }

    /// <summary>
    /// The effective durability of the replication group. When Durability is set to default, the service resolves the actual durability based on the engine version, cluster mode, and other parameters. This field reflects the resolved value. For more information, see Configuring Durability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EffectiveDurability")]
    public EffectiveDurability? EffectiveDurability { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationGroupAmazonElastiCacheOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && Description.ValueEquals(other.Description)
            && GlobalReplicationGroupInfo.ValueEquals(other.GlobalReplicationGroupInfo)
            && Status.ValueEquals(other.Status)
            && PendingModifiedValues.ValueEquals(other.PendingModifiedValues)
            && MemberClusters.ValueEquals(other.MemberClusters)
            && NodeGroups.ValueEquals(other.NodeGroups)
            && SnapshottingClusterId.ValueEquals(other.SnapshottingClusterId)
            && AutomaticFailover.ValueEquals(other.AutomaticFailover)
            && MultiAz.ValueEquals(other.MultiAz)
            && ConfigurationEndpoint.ValueEquals(other.ConfigurationEndpoint)
            && SnapshotRetentionLimit.ValueEquals(other.SnapshotRetentionLimit)
            && SnapshotWindow.ValueEquals(other.SnapshotWindow)
            && ClusterEnabled.ValueEquals(other.ClusterEnabled)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && AuthTokenEnabled.ValueEquals(other.AuthTokenEnabled)
            && AuthTokenLastModifiedDate.ValueEquals(other.AuthTokenLastModifiedDate)
            && TransitEncryptionEnabled.ValueEquals(other.TransitEncryptionEnabled)
            && AtRestEncryptionEnabled.ValueEquals(other.AtRestEncryptionEnabled)
            && MemberClustersOutpostArns.ValueEquals(other.MemberClustersOutpostArns)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && StorageEncryptionType.ValueEquals(other.StorageEncryptionType)
            && Arn.ValueEquals(other.Arn)
            && UserGroupIds.ValueEquals(other.UserGroupIds)
            && LogDeliveryConfigurations.ValueEquals(other.LogDeliveryConfigurations)
            && ReplicationGroupCreateTime.ValueEquals(other.ReplicationGroupCreateTime)
            && DataTiering.ValueEquals(other.DataTiering)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && NetworkType.ValueEquals(other.NetworkType)
            && IpDiscovery.ValueEquals(other.IpDiscovery)
            && TransitEncryptionMode.ValueEquals(other.TransitEncryptionMode)
            && ClusterMode.ValueEquals(other.ClusterMode)
            && Engine.ValueEquals(other.Engine)
            && Durability.ValueEquals(other.Durability)
            && EffectiveDurability.ValueEquals(other.EffectiveDurability)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationGroupId);
        hash.AddValue(Description);
        hash.AddValue(GlobalReplicationGroupInfo);
        hash.AddValue(Status);
        hash.AddValue(PendingModifiedValues);
        hash.AddValue(MemberClusters);
        hash.AddValue(NodeGroups);
        hash.AddValue(SnapshottingClusterId);
        hash.AddValue(AutomaticFailover);
        hash.AddValue(MultiAz);
        hash.AddValue(ConfigurationEndpoint);
        hash.AddValue(SnapshotRetentionLimit);
        hash.AddValue(SnapshotWindow);
        hash.AddValue(ClusterEnabled);
        hash.AddValue(CacheNodeType);
        hash.AddValue(AuthTokenEnabled);
        hash.AddValue(AuthTokenLastModifiedDate);
        hash.AddValue(TransitEncryptionEnabled);
        hash.AddValue(AtRestEncryptionEnabled);
        hash.AddValue(MemberClustersOutpostArns);
        hash.AddValue(KmsKeyId);
        hash.AddValue(StorageEncryptionType);
        hash.AddValue(Arn);
        hash.AddValue(UserGroupIds);
        hash.AddValue(LogDeliveryConfigurations);
        hash.AddValue(ReplicationGroupCreateTime);
        hash.AddValue(DataTiering);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(NetworkType);
        hash.AddValue(IpDiscovery);
        hash.AddValue(TransitEncryptionMode);
        hash.AddValue(ClusterMode);
        hash.AddValue(Engine);
        hash.AddValue(Durability);
        hash.AddValue(EffectiveDurability);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
