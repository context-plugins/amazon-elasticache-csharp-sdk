using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record CacheCluster
{
    /// <summary>
    /// The user-supplied identifier of the cluster. This identifier is a unique key that identifies a cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterId")]
    public string? CacheClusterId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationEndpoint")]
    public Endpoint? ConfigurationEndpoint { get; init; }

    /// <summary>
    /// The URL of the web page where you can download the latest ElastiCache client library.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientDownloadLandingPage")]
    public string? ClientDownloadLandingPage { get; init; }

    /// <summary>
    /// The name of the compute and memory capacity node type for the cluster. The following node types are supported by ElastiCache. Generally speaking, the current generation types provide more memory and computational power at lower cost when compared to their equivalent previous generation counterparts. General purpose: Current generation: M7g node types: cache.m7g.large, cache.m7g.xlarge, cache.m7g.2xlarge, cache.m7g.4xlarge, cache.m7g.8xlarge, cache.m7g.12xlarge, cache.m7g.16xlarge For region availability, see Supported Node Types M6g node types (available only for Redis OSS engine version 5.0.6
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// The name of the cache engine (memcached or redis) to be used for this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The version of the cache engine that is used in this cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The current state of this cluster, one of the following values: available, creating, deleted, deleting, incompatible-network, modifying, rebooting cluster nodes, restore-failed, or snapshotting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterStatus")]
    public string? CacheClusterStatus { get; init; }

    /// <summary>
    /// The number of cache nodes in the cluster. For clusters running Valkey or Redis OSS, this value must be 1. For clusters running Memcached, this value must be between 1 and 40.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumCacheNodes")]
    public int? NumCacheNodes { get; init; }

    /// <summary>
    /// The name of the Availability Zone in which the cluster is located or "Multiple" if the cache nodes are located in different Availability Zones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredAvailabilityZone")]
    public string? PreferredAvailabilityZone { get; init; }

    /// <summary>
    /// The outpost ARN in which the cache cluster is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredOutpostArn")]
    public string? PreferredOutpostArn { get; init; }

    /// <summary>
    /// The date and time when the cluster was created.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingModifiedValues")]
    public PendingModifiedValues? PendingModifiedValues { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationConfiguration")]
    public NotificationConfiguration? NotificationConfiguration { get; init; }

    /// <summary>
    /// A list of cache security group elements, composed of name and status sub-elements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSecurityGroups")]
    public IReadOnlyList<CacheSecurityGroupMembership>? CacheSecurityGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheParameterGroup")]
    public CacheParameterGroupStatus? CacheParameterGroup { get; init; }

    /// <summary>
    /// The name of the cache subnet group associated with the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSubnetGroupName")]
    public string? CacheSubnetGroupName { get; init; }

    /// <summary>
    /// A list of cache nodes that are members of the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodes")]
    public IReadOnlyList<CacheNode>? CacheNodes { get; init; }

    /// <summary>
    /// If you are running Valkey or Redis OSS engine version 6.0 or later, set this parameter to yes if you want to opt-in to the next auto minor version upgrade campaign. This parameter is disabled for previous versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// A list of VPC Security Groups associated with the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<SecurityGroupMembership>? SecurityGroups { get; init; }

    /// <summary>
    /// The replication group to which this cluster belongs. If this field is empty, the cluster is not associated with any replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupId")]
    public string? ReplicationGroupId { get; init; }

    /// <summary>
    /// The number of days for which ElastiCache retains automatic cluster snapshots before deleting them. For example, if you set SnapshotRetentionLimit to 5, a snapshot that was taken today is retained for 5 days before being deleted. If the value of SnapshotRetentionLimit is set to zero (0), backups are turned off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotRetentionLimit")]
    public int? SnapshotRetentionLimit { get; init; }

    /// <summary>
    /// The daily time range (in UTC) during which ElastiCache begins taking a daily snapshot of your cluster. Example: 05:00-09:00
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotWindow")]
    public string? SnapshotWindow { get; init; }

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
    /// A flag that enables encryption at-rest when set to true. You cannot modify the value of AtRestEncryptionEnabled after the cluster is created. To enable at-rest encryption on a cluster you must set AtRestEncryptionEnabled to true when you create a cluster. Required: Only available when creating a replication group in an Amazon VPC using Redis OSS version 3.2.6, 4.x or later. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AtRestEncryptionEnabled")]
    public bool? AtRestEncryptionEnabled { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the cache cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ARN")]
    public string? Arn { get; init; }

    /// <summary>
    /// A boolean value indicating whether log delivery is enabled for the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupLogDeliveryEnabled")]
    public bool? ReplicationGroupLogDeliveryEnabled { get; init; }

    /// <summary>
    /// Returns the destination, format and type of the logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDeliveryConfigurations")]
    public IReadOnlyList<LogDeliveryConfiguration>? LogDeliveryConfigurations { get; init; }

    /// <summary>
    /// Must be either ipv4 | ipv6 | dual_stack. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 7.1 or Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkType? NetworkType { get; init; }

    /// <summary>
    /// The network type associated with the cluster, either ipv4 | ipv6. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 or Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpDiscovery")]
    public IpDiscovery? IpDiscovery { get; init; }

    /// <summary>
    /// A setting that allows you to migrate your clients to use in-transit encryption, with no downtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionMode")]
    public TransitEncryptionMode? TransitEncryptionMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CacheCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CacheClusterId.ValueEquals(other.CacheClusterId)
            && ConfigurationEndpoint.ValueEquals(other.ConfigurationEndpoint)
            && ClientDownloadLandingPage.ValueEquals(other.ClientDownloadLandingPage)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && CacheClusterStatus.ValueEquals(other.CacheClusterStatus)
            && NumCacheNodes.ValueEquals(other.NumCacheNodes)
            && PreferredAvailabilityZone.ValueEquals(other.PreferredAvailabilityZone)
            && PreferredOutpostArn.ValueEquals(other.PreferredOutpostArn)
            && CacheClusterCreateTime.ValueEquals(other.CacheClusterCreateTime)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && PendingModifiedValues.ValueEquals(other.PendingModifiedValues)
            && NotificationConfiguration.ValueEquals(other.NotificationConfiguration)
            && CacheSecurityGroups.ValueEquals(other.CacheSecurityGroups)
            && CacheParameterGroup.ValueEquals(other.CacheParameterGroup)
            && CacheSubnetGroupName.ValueEquals(other.CacheSubnetGroupName)
            && CacheNodes.ValueEquals(other.CacheNodes)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && SnapshotRetentionLimit.ValueEquals(other.SnapshotRetentionLimit)
            && SnapshotWindow.ValueEquals(other.SnapshotWindow)
            && AuthTokenEnabled.ValueEquals(other.AuthTokenEnabled)
            && AuthTokenLastModifiedDate.ValueEquals(other.AuthTokenLastModifiedDate)
            && TransitEncryptionEnabled.ValueEquals(other.TransitEncryptionEnabled)
            && AtRestEncryptionEnabled.ValueEquals(other.AtRestEncryptionEnabled)
            && Arn.ValueEquals(other.Arn)
            && ReplicationGroupLogDeliveryEnabled.ValueEquals(other.ReplicationGroupLogDeliveryEnabled)
            && LogDeliveryConfigurations.ValueEquals(other.LogDeliveryConfigurations)
            && NetworkType.ValueEquals(other.NetworkType)
            && IpDiscovery.ValueEquals(other.IpDiscovery)
            && TransitEncryptionMode.ValueEquals(other.TransitEncryptionMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CacheClusterId);
        hash.AddValue(ConfigurationEndpoint);
        hash.AddValue(ClientDownloadLandingPage);
        hash.AddValue(CacheNodeType);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(CacheClusterStatus);
        hash.AddValue(NumCacheNodes);
        hash.AddValue(PreferredAvailabilityZone);
        hash.AddValue(PreferredOutpostArn);
        hash.AddValue(CacheClusterCreateTime);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(PendingModifiedValues);
        hash.AddValue(NotificationConfiguration);
        hash.AddValue(CacheSecurityGroups);
        hash.AddValue(CacheParameterGroup);
        hash.AddValue(CacheSubnetGroupName);
        hash.AddValue(CacheNodes);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(SecurityGroups);
        hash.AddValue(ReplicationGroupId);
        hash.AddValue(SnapshotRetentionLimit);
        hash.AddValue(SnapshotWindow);
        hash.AddValue(AuthTokenEnabled);
        hash.AddValue(AuthTokenLastModifiedDate);
        hash.AddValue(TransitEncryptionEnabled);
        hash.AddValue(AtRestEncryptionEnabled);
        hash.AddValue(Arn);
        hash.AddValue(ReplicationGroupLogDeliveryEnabled);
        hash.AddValue(LogDeliveryConfigurations);
        hash.AddValue(NetworkType);
        hash.AddValue(IpDiscovery);
        hash.AddValue(TransitEncryptionMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
