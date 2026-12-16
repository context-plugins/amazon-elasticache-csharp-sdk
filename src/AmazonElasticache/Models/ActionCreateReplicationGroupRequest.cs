using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record ActionCreateReplicationGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "CreateReplicationGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The replication group identifier. This parameter is stored as a lowercase string. Constraints: A name must contain from 1 to 40 alphanumeric characters or hyphens. The first character must be a letter. A name cannot end with a hyphen or contain two consecutive hyphens.
    /// </summary>
    [JsonPropertyName("ReplicationGroupId")]
    public required string ReplicationGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A user-created description for the replication group.
    /// </summary>
    [JsonPropertyName("ReplicationGroupDescription")]
    public required string ReplicationGroupDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Global datastore
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalReplicationGroupId")]
    public string? GlobalReplicationGroupId { get; init; }

    /// <summary>
    /// The identifier of the cluster that serves as the primary for this replication group. This cluster must already exist and have a status of available. This parameter is not required if NumCacheClusters, NumNodeGroups, or ReplicasPerNodeGroup is specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryClusterId")]
    public string? PrimaryClusterId { get; init; }

    /// <summary>
    /// Specifies whether a read-only replica is automatically promoted to read/write primary if the existing primary fails. AutomaticFailoverEnabled must be enabled for Valkey or Redis OSS (cluster mode enabled) replication groups. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFailoverEnabled")]
    public bool? AutomaticFailoverEnabled { get; init; }

    /// <summary>
    /// A flag indicating if you have Multi-AZ enabled to enhance fault tolerance. For more information, see Minimizing Downtime: Multi-AZ.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZEnabled")]
    public bool? MultiAzEnabled { get; init; }

    /// <summary>
    /// The number of clusters this replication group initially has. This parameter is not used if there is more than one node group (shard). You should use ReplicasPerNodeGroup instead. If AutomaticFailoverEnabled is true, the value of this parameter must be at least 2. If AutomaticFailoverEnabled is false you can omit this parameter (it will default to 1), or you can explicitly set it to a value between 2 and 6. The maximum permitted value for NumCacheClusters is 6 (1 primary plus 5 replicas).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumCacheClusters")]
    public int? NumCacheClusters { get; init; }

    /// <summary>
    /// A list of EC2 Availability Zones in which the replication group's clusters are created. The order of the Availability Zones in the list is the order in which clusters are allocated. The primary cluster is created in the first AZ in the list. This parameter is not used if there is more than one node group (shard). You should use NodeGroupConfiguration instead. If you are creating your replication group in an Amazon VPC (recommended), you can only locate clusters in Availability Zones associated with the subnets in the selected subnet group. The number of Availability Zones listed must equal the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredCacheClusterAZs")]
    public IReadOnlyList<string>? PreferredCacheClusterAZs { get; init; }

    /// <summary>
    /// An optional parameter that specifies the number of node groups (shards) for this Valkey or Redis OSS (cluster mode enabled) replication group. For Valkey or Redis OSS (cluster mode disabled) either omit this parameter or set it to 1. Default: 1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumNodeGroups")]
    public int? NumNodeGroups { get; init; }

    /// <summary>
    /// An optional parameter that specifies the number of replica nodes in each node group (shard). Valid values are 0 to 5.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicasPerNodeGroup")]
    public int? ReplicasPerNodeGroup { get; init; }

    /// <summary>
    /// A list of node group (shard) configuration options. Each node group (shard) configuration has the following members: PrimaryAvailabilityZone, ReplicaAvailabilityZones, ReplicaCount, and Slots. If you're creating a Valkey or Redis OSS (cluster mode disabled) or a Valkey or Redis OSS (cluster mode enabled) replication group, you can use this parameter to individually configure each node group (shard), or you can omit this parameter. However, it is required when seeding a Valkey or Redis OSS (cluster mode enabled) cluster from a S3 rdb file. You must configure each node group (shard) using this p
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupConfiguration")]
    public IReadOnlyList<NodeGroupConfiguration>? NodeGroupConfiguration { get; init; }

    /// <summary>
    /// The compute and memory capacity of the nodes in the node group (shard). The following node types are supported by ElastiCache. Generally speaking, the current generation types provide more memory and computational power at lower cost when compared to their equivalent previous generation counterparts. General purpose: Current generation: M7g node types: cache.m7g.large, cache.m7g.xlarge, cache.m7g.2xlarge, cache.m7g.4xlarge, cache.m7g.8xlarge, cache.m7g.12xlarge, cache.m7g.16xlarge For region availability, see Supported Node Types M6g node types (available only for Redis OSS engine version 5.0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// The name of the cache engine to be used for the clusters in this replication group. The value must be set to valkey or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The version number of the cache engine to be used for the clusters in this replication group. To view the supported cache engine versions, use the DescribeCacheEngineVersions operation. Important: You can upgrade to a newer engine version (see Selecting a Cache Engine and Version) in the ElastiCache User Guide, but you cannot downgrade to an earlier engine version. If you want to use an earlier engine version, you must delete the existing cluster or replication group and create it anew with the earlier engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The name of the parameter group to associate with this replication group. If this argument is omitted, the default cache parameter group for the specified engine is used. If you are running Valkey or Redis OSS version 3.2.4 or later, only one node group (shard), and want to use a default parameter group, we recommend that you specify the parameter group by name. To create a Valkey or Redis OSS (cluster mode disabled) replication group, use CacheParameterGroupName=default.redis3.2. To create a Valkey or Redis OSS (cluster mode enabled) replication group, use CacheParameterGroupName=default.redi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheParameterGroupName")]
    public string? CacheParameterGroupName { get; init; }

    /// <summary>
    /// The name of the cache subnet group to be used for the replication group. If you're going to launch your cluster in an Amazon VPC, you need to create a subnet group before you start creating a cluster. For more information, see Subnets and Subnet Groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSubnetGroupName")]
    public string? CacheSubnetGroupName { get; init; }

    /// <summary>
    /// A list of cache security group names to associate with this replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSecurityGroupNames")]
    public IReadOnlyList<string>? CacheSecurityGroupNames { get; init; }

    /// <summary>
    /// One or more Amazon VPC security groups associated with this replication group. Use this parameter only when you are creating a replication group in an Amazon Virtual Private Cloud (Amazon VPC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// A list of tags to be added to this resource. Tags are comma-separated key,value pairs (e.g. Key=myKey, Value=myKeyValue. You can include multiple tags as shown following: Key=myKey, Value=myKeyValue Key=mySecondKey, Value=mySecondKeyValue. Tags on replication groups will be replicated to all nodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// A list of Amazon Resource Names (ARN) that uniquely identify the Valkey or Redis OSS RDB snapshot files stored in Amazon S3. The snapshot files are used to populate the new replication group. The Amazon S3 object name in the ARN cannot contain any commas. The new replication group will have the number of node groups (console: shards) specified by the parameter NumNodeGroups or the number of node groups configured by NodeGroupConfiguration regardless of the number of ARNs specified here. Example of an Amazon S3 ARN: arn:aws:s3:::my_bucket/snapshot1.rdb
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotArns")]
    public IReadOnlyList<string>? SnapshotArns { get; init; }

    /// <summary>
    /// The name of a snapshot from which to restore data into the new replication group. The snapshot status changes to restoring while the new replication group is being created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotName")]
    public string? SnapshotName { get; init; }

    /// <summary>
    /// Specifies the weekly time range during which maintenance on the cluster is performed. It is specified as a range in the format ddd:hh24:mi-ddd:hh24:mi (24H Clock UTC). The minimum maintenance window is a 60 minute period. Valid values for ddd are: sun mon tue wed thu fri sat Example: sun:23:00-mon:01:30
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// The port number on which each member of the replication group accepts connections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Port")]
    public int? Port { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Simple Notification Service (SNS) topic to which notifications are sent. The Amazon SNS topic owner must be the same as the cluster owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTopicArn")]
    public string? NotificationTopicArn { get; init; }

    /// <summary>
    /// If you are running Valkey 7.2 and above or Redis OSS engine version 6.0 and above, set this parameter to yes to opt-in to the next auto minor version upgrade campaign. This parameter is disabled for previous versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// The number of days for which ElastiCache retains automatic snapshots before deleting them. For example, if you set SnapshotRetentionLimit to 5, a snapshot that was taken today is retained for 5 days before being deleted. Default: 0 (i.e., automatic backups are disabled for this cluster).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotRetentionLimit")]
    public int? SnapshotRetentionLimit { get; init; }

    /// <summary>
    /// The daily time range (in UTC) during which ElastiCache begins taking a daily snapshot of your node group (shard). Example: 05:00-09:00 If you do not specify this parameter, ElastiCache automatically chooses an appropriate time range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotWindow")]
    public string? SnapshotWindow { get; init; }

    /// <summary>
    /// Reserved parameter. The password used to access a password protected server. AuthToken can be specified only on replication groups where TransitEncryptionEnabled is true. For HIPAA compliance, you must specify TransitEncryptionEnabled as true, an AuthToken, and a CacheSubnetGroup. Password constraints: Must be only printable ASCII characters. Must be at least 16 characters and no more than 128 characters in length. The only permitted printable special characters are !, &amp;, #, $, ^, , and -. Other printable special characters cannot be used in the AUTH token. For more information, see AUTH passw
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthToken")]
    public string? AuthToken { get; init; }

    /// <summary>
    /// A flag that enables in-transit encryption when set to true. This parameter is valid only if the Engine parameter is redis, the EngineVersion parameter is 3.2.6, 4.x or later, and the cluster is being created in an Amazon VPC. If you enable in-transit encryption, you must also specify a value for CacheSubnetGroup. Required: Only available when creating a replication group in an Amazon VPC using Redis OSS version 3.2.6, 4.x or later. Default: false For HIPAA compliance, you must specify TransitEncryptionEnabled as true, an AuthToken, and a CacheSubnetGroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionEnabled")]
    public bool? TransitEncryptionEnabled { get; init; }

    /// <summary>
    /// A flag that enables encryption at-rest on the replication group when set to true. In some cases, encryption at-rest may be enabled even when this value is false. Use StorageEncryptionType to view the effective encryption state of a cluster. You cannot modify the value of AtRestEncryptionEnabled after the replication group is created. Default: true when using Valkey, false when using Redis OSS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AtRestEncryptionEnabled")]
    public bool? AtRestEncryptionEnabled { get; init; }

    /// <summary>
    /// The ID of the KMS key used to encrypt the disk in the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The user group to associate with the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupIds")]
    public IReadOnlyList<string>? UserGroupIds { get; init; }

    /// <summary>
    /// Specifies the destination, format and type of the logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDeliveryConfigurations")]
    public IReadOnlyList<LogDeliveryConfigurationRequest>? LogDeliveryConfigurations { get; init; }

    /// <summary>
    /// Enables data tiering. Data tiering is only supported for replication groups using the r6gd node type. This parameter must be set to true when using r6gd nodes. For more information, see Data tiering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTieringEnabled")]
    public bool? DataTieringEnabled { get; init; }

    /// <summary>
    /// Must be either ipv4 | ipv6 | dual_stack. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 and Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeVariantJzfevc? NetworkType { get; init; }

    /// <summary>
    /// The network type you choose when creating a replication group, either ipv4 | ipv6. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 or Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpDiscovery")]
    public IpDiscoveryVariantYbmtmj? IpDiscovery { get; init; }

    /// <summary>
    /// A setting that allows you to migrate your clients to use in-transit encryption, with no downtime. When setting TransitEncryptionEnabled to true, you can set your TransitEncryptionMode to preferred in the same request, to allow both encrypted and unencrypted connections at the same time. Once you migrate all your Valkey or Redis OSS clients to use encrypted connections you can modify the value to required to allow encrypted connections only. Setting TransitEncryptionMode to required is a two-step process that requires you to first set the TransitEncryptionMode to preferred, after that you can s
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionMode")]
    public TransitEncryptionModeVariantOqoorr? TransitEncryptionMode { get; init; }

    /// <summary>
    /// Enabled or Disabled. To modify cluster mode from Disabled to Enabled, you must first set the cluster mode to Compatible. Compatible mode allows your Valkey or Redis OSS clients to connect using both cluster mode enabled and cluster mode disabled. After you migrate all Valkey or Redis OSS clients to use cluster mode enabled, you can then complete cluster mode configuration and set the cluster mode to Enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterMode")]
    public ClusterMode? ClusterMode { get; init; }

    /// <summary>
    /// The name of the snapshot used to create a replication group. Available for Valkey, Redis OSS only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessCacheSnapshotName")]
    public string? ServerlessCacheSnapshotName { get; init; }

    /// <summary>
    /// Specifies the durability setting for the replication group. When set to default, the service determines the effective durability based on the engine version, cluster mode, and other parameters. The resolved setting is reflected in the EffectiveDurability property of the replication group. For more information, see Durability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Durability")]
    public Durability? Durability { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateReplicationGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && ReplicationGroupDescription.ValueEquals(other.ReplicationGroupDescription)
            && GlobalReplicationGroupId.ValueEquals(other.GlobalReplicationGroupId)
            && PrimaryClusterId.ValueEquals(other.PrimaryClusterId)
            && AutomaticFailoverEnabled.ValueEquals(other.AutomaticFailoverEnabled)
            && MultiAzEnabled.ValueEquals(other.MultiAzEnabled)
            && NumCacheClusters.ValueEquals(other.NumCacheClusters)
            && PreferredCacheClusterAZs.ValueEquals(other.PreferredCacheClusterAZs)
            && NumNodeGroups.ValueEquals(other.NumNodeGroups)
            && ReplicasPerNodeGroup.ValueEquals(other.ReplicasPerNodeGroup)
            && NodeGroupConfiguration.ValueEquals(other.NodeGroupConfiguration)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && CacheParameterGroupName.ValueEquals(other.CacheParameterGroupName)
            && CacheSubnetGroupName.ValueEquals(other.CacheSubnetGroupName)
            && CacheSecurityGroupNames.ValueEquals(other.CacheSecurityGroupNames)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && Tags.ValueEquals(other.Tags)
            && SnapshotArns.ValueEquals(other.SnapshotArns)
            && SnapshotName.ValueEquals(other.SnapshotName)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && Port.ValueEquals(other.Port)
            && NotificationTopicArn.ValueEquals(other.NotificationTopicArn)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && SnapshotRetentionLimit.ValueEquals(other.SnapshotRetentionLimit)
            && SnapshotWindow.ValueEquals(other.SnapshotWindow)
            && AuthToken.ValueEquals(other.AuthToken)
            && TransitEncryptionEnabled.ValueEquals(other.TransitEncryptionEnabled)
            && AtRestEncryptionEnabled.ValueEquals(other.AtRestEncryptionEnabled)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && UserGroupIds.ValueEquals(other.UserGroupIds)
            && LogDeliveryConfigurations.ValueEquals(other.LogDeliveryConfigurations)
            && DataTieringEnabled.ValueEquals(other.DataTieringEnabled)
            && NetworkType.ValueEquals(other.NetworkType)
            && IpDiscovery.ValueEquals(other.IpDiscovery)
            && TransitEncryptionMode.ValueEquals(other.TransitEncryptionMode)
            && ClusterMode.ValueEquals(other.ClusterMode)
            && ServerlessCacheSnapshotName.ValueEquals(other.ServerlessCacheSnapshotName)
            && Durability.ValueEquals(other.Durability)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ReplicationGroupId);
        hash.AddValue(ReplicationGroupDescription);
        hash.AddValue(GlobalReplicationGroupId);
        hash.AddValue(PrimaryClusterId);
        hash.AddValue(AutomaticFailoverEnabled);
        hash.AddValue(MultiAzEnabled);
        hash.AddValue(NumCacheClusters);
        hash.AddValue(PreferredCacheClusterAZs);
        hash.AddValue(NumNodeGroups);
        hash.AddValue(ReplicasPerNodeGroup);
        hash.AddValue(NodeGroupConfiguration);
        hash.AddValue(CacheNodeType);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(CacheParameterGroupName);
        hash.AddValue(CacheSubnetGroupName);
        hash.AddValue(CacheSecurityGroupNames);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(Tags);
        hash.AddValue(SnapshotArns);
        hash.AddValue(SnapshotName);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(Port);
        hash.AddValue(NotificationTopicArn);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(SnapshotRetentionLimit);
        hash.AddValue(SnapshotWindow);
        hash.AddValue(AuthToken);
        hash.AddValue(TransitEncryptionEnabled);
        hash.AddValue(AtRestEncryptionEnabled);
        hash.AddValue(KmsKeyId);
        hash.AddValue(UserGroupIds);
        hash.AddValue(LogDeliveryConfigurations);
        hash.AddValue(DataTieringEnabled);
        hash.AddValue(NetworkType);
        hash.AddValue(IpDiscovery);
        hash.AddValue(TransitEncryptionMode);
        hash.AddValue(ClusterMode);
        hash.AddValue(ServerlessCacheSnapshotName);
        hash.AddValue(Durability);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
