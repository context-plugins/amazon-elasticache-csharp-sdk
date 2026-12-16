using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record ActionModifyReplicationGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "ModifyReplicationGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The identifier of the replication group to modify.
    /// </summary>
    [JsonPropertyName("ReplicationGroupId")]
    public required string ReplicationGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the replication group. Maximum length is 255 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupDescription")]
    public string? ReplicationGroupDescription { get; init; }

    /// <summary>
    /// For replication groups with a single primary, if this parameter is specified, ElastiCache promotes the specified cluster in the specified replication group to the primary role. The nodes of all other clusters in the replication group are read replicas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryClusterId")]
    public string? PrimaryClusterId { get; init; }

    /// <summary>
    /// The cluster ID that is used as the daily snapshot source for the replication group. This parameter cannot be set for Valkey or Redis OSS (cluster mode enabled) replication groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshottingClusterId")]
    public string? SnapshottingClusterId { get; init; }

    /// <summary>
    /// Determines whether a read replica is automatically promoted to read/write primary if the existing primary encounters a failure. Valid values: true | false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFailoverEnabled")]
    public bool? AutomaticFailoverEnabled { get; init; }

    /// <summary>
    /// A flag to indicate MultiAZ is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAZEnabled")]
    public bool? MultiAzEnabled { get; init; }

    /// <summary>
    /// Deprecated. This parameter is not used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupId")]
    public string? NodeGroupId { get; init; }

    /// <summary>
    /// A list of cache security group names to authorize for the clusters in this replication group. This change is asynchronously applied as soon as possible. This parameter can be used only with replication group containing clusters running outside of an Amazon Virtual Private Cloud (Amazon VPC). Constraints: Must contain no more than 255 alphanumeric characters. Must not be Default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSecurityGroupNames")]
    public IReadOnlyList<string>? CacheSecurityGroupNames { get; init; }

    /// <summary>
    /// Specifies the VPC Security Groups associated with the clusters in the replication group. This parameter can be used only with replication group containing clusters running in an Amazon Virtual Private Cloud (Amazon VPC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// Specifies the weekly time range during which maintenance on the cluster is performed. It is specified as a range in the format ddd:hh24:mi-ddd:hh24:mi (24H Clock UTC). The minimum maintenance window is a 60 minute period. Valid values for ddd are: sun mon tue wed thu fri sat Example: sun:23:00-mon:01:30
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon SNS topic to which notifications are sent. The Amazon SNS topic owner must be same as the replication group owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTopicArn")]
    public string? NotificationTopicArn { get; init; }

    /// <summary>
    /// The name of the cache parameter group to apply to all of the clusters in this replication group. This change is asynchronously applied as soon as possible for parameters when the ApplyImmediately parameter is specified as true for this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheParameterGroupName")]
    public string? CacheParameterGroupName { get; init; }

    /// <summary>
    /// The status of the Amazon SNS notification topic for the replication group. Notifications are sent only if the status is active. Valid values: active | inactive
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotificationTopicStatus")]
    public string? NotificationTopicStatus { get; init; }

    /// <summary>
    /// If true, this parameter causes the modifications in this request and any pending modifications to be applied, asynchronously and as soon as possible, regardless of the PreferredMaintenanceWindow setting for the replication group. If false, changes to the nodes in the replication group are applied on the next maintenance reboot, or the next failure reboot, whichever occurs first. Valid values: true | false Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyImmediately")]
    public bool? ApplyImmediately { get; init; }

    /// <summary>
    /// Modifies the engine listed in a replication group message. The options are valkey, memcached or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The upgraded version of the cache engine to be run on the clusters in the replication group. Important: You can upgrade to a newer engine version (see Selecting a Cache Engine and Version), but you cannot downgrade to an earlier engine version. If you want to use an earlier engine version, you must delete the existing replication group and create it anew with the earlier engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// If you are running Valkey or Redis OSS engine version 6.0 or later, set this parameter to yes if you want to opt-in to the next auto minor version upgrade campaign. This parameter is disabled for previous versions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMinorVersionUpgrade")]
    public bool? AutoMinorVersionUpgrade { get; init; }

    /// <summary>
    /// The number of days for which ElastiCache retains automatic node group (shard) snapshots before deleting them. For example, if you set SnapshotRetentionLimit to 5, a snapshot that was taken today is retained for 5 days before being deleted. Important If the value of SnapshotRetentionLimit is set to zero (0), backups are turned off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotRetentionLimit")]
    public int? SnapshotRetentionLimit { get; init; }

    /// <summary>
    /// The daily time range (in UTC) during which ElastiCache begins taking a daily snapshot of the node group (shard) specified by SnapshottingClusterId. Example: 05:00-09:00 If you do not specify this parameter, ElastiCache automatically chooses an appropriate time range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotWindow")]
    public string? SnapshotWindow { get; init; }

    /// <summary>
    /// A valid cache node type that you want to scale this replication group to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// Reserved parameter. The password used to access a password protected server. This parameter must be specified with the auth-token-update-strategy parameter. Password constraints: Must be only printable ASCII characters Must be at least 16 characters and no more than 128 characters in length Cannot contain any of the following characters: '/', '"', or '@', '%' For more information, see AUTH password at AUTH.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthToken")]
    public string? AuthToken { get; init; }

    /// <summary>
    /// Specifies the strategy to use to update the AUTH token. This parameter must be specified with the auth-token parameter. Possible values: ROTATE - default, if no update strategy is provided SET - allowed only after ROTATE DELETE - allowed only when transitioning to RBAC For more information, see Authenticating Users with AUTH
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthTokenUpdateStrategy")]
    public AuthTokenUpdateStrategy? AuthTokenUpdateStrategy { get; init; }

    /// <summary>
    /// The ID of the user group you are associating with the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupIdsToAdd")]
    public IReadOnlyList<string>? UserGroupIdsToAdd { get; init; }

    /// <summary>
    /// The ID of the user group to disassociate from the replication group, meaning the users in the group no longer can access the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupIdsToRemove")]
    public IReadOnlyList<string>? UserGroupIdsToRemove { get; init; }

    /// <summary>
    /// Removes the user group associated with this replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveUserGroups")]
    public bool? RemoveUserGroups { get; init; }

    /// <summary>
    /// Specifies the destination, format and type of the logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDeliveryConfigurations")]
    public IReadOnlyList<LogDeliveryConfigurationRequest>? LogDeliveryConfigurations { get; init; }

    /// <summary>
    /// The network type you choose when modifying a cluster, either ipv4 | ipv6. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 and Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpDiscovery")]
    public IpDiscoveryVariantWodyik? IpDiscovery { get; init; }

    /// <summary>
    /// A flag that enables in-transit encryption when set to true. If you are enabling in-transit encryption for an existing cluster, you must also set TransitEncryptionMode to preferred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionEnabled")]
    public bool? TransitEncryptionEnabled { get; init; }

    /// <summary>
    /// A setting that allows you to migrate your clients to use in-transit encryption, with no downtime. You must set TransitEncryptionEnabled to true, for your existing cluster, and set TransitEncryptionMode to preferred in the same request to allow both encrypted and unencrypted connections at the same time. Once you migrate all your Valkey or Redis OSS clients to use encrypted connections you can set the value to required to allow encrypted connections only. Setting TransitEncryptionMode to required is a two-step process that requires you to first set the TransitEncryptionMode to preferred, after
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionMode")]
    public TransitEncryptionModeVariantQdyhgk? TransitEncryptionMode { get; init; }

    /// <summary>
    /// Enabled or Disabled. To modify cluster mode from Disabled to Enabled, you must first set the cluster mode to Compatible. Compatible mode allows your Valkey or Redis OSS clients to connect using both cluster mode enabled and cluster mode disabled. After you migrate all Valkey or Redis OSS clients to use cluster mode enabled, you can then complete cluster mode configuration and set the cluster mode to Enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterMode")]
    public ClusterMode? ClusterMode { get; init; }

    /// <summary>
    /// Specifies the durability setting for the replication group. Use this parameter to change the durability mode of an existing replication group, for example from sync to async or vice versa. For more information, see Durability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Durability")]
    public DurabilityVariantXgnqjm? Durability { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyReplicationGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && ReplicationGroupDescription.ValueEquals(other.ReplicationGroupDescription)
            && PrimaryClusterId.ValueEquals(other.PrimaryClusterId)
            && SnapshottingClusterId.ValueEquals(other.SnapshottingClusterId)
            && AutomaticFailoverEnabled.ValueEquals(other.AutomaticFailoverEnabled)
            && MultiAzEnabled.ValueEquals(other.MultiAzEnabled)
            && NodeGroupId.ValueEquals(other.NodeGroupId)
            && CacheSecurityGroupNames.ValueEquals(other.CacheSecurityGroupNames)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && NotificationTopicArn.ValueEquals(other.NotificationTopicArn)
            && CacheParameterGroupName.ValueEquals(other.CacheParameterGroupName)
            && NotificationTopicStatus.ValueEquals(other.NotificationTopicStatus)
            && ApplyImmediately.ValueEquals(other.ApplyImmediately)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && AutoMinorVersionUpgrade.ValueEquals(other.AutoMinorVersionUpgrade)
            && SnapshotRetentionLimit.ValueEquals(other.SnapshotRetentionLimit)
            && SnapshotWindow.ValueEquals(other.SnapshotWindow)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && AuthToken.ValueEquals(other.AuthToken)
            && AuthTokenUpdateStrategy.ValueEquals(other.AuthTokenUpdateStrategy)
            && UserGroupIdsToAdd.ValueEquals(other.UserGroupIdsToAdd)
            && UserGroupIdsToRemove.ValueEquals(other.UserGroupIdsToRemove)
            && RemoveUserGroups.ValueEquals(other.RemoveUserGroups)
            && LogDeliveryConfigurations.ValueEquals(other.LogDeliveryConfigurations)
            && IpDiscovery.ValueEquals(other.IpDiscovery)
            && TransitEncryptionEnabled.ValueEquals(other.TransitEncryptionEnabled)
            && TransitEncryptionMode.ValueEquals(other.TransitEncryptionMode)
            && ClusterMode.ValueEquals(other.ClusterMode)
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
        hash.AddValue(PrimaryClusterId);
        hash.AddValue(SnapshottingClusterId);
        hash.AddValue(AutomaticFailoverEnabled);
        hash.AddValue(MultiAzEnabled);
        hash.AddValue(NodeGroupId);
        hash.AddValue(CacheSecurityGroupNames);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(NotificationTopicArn);
        hash.AddValue(CacheParameterGroupName);
        hash.AddValue(NotificationTopicStatus);
        hash.AddValue(ApplyImmediately);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(AutoMinorVersionUpgrade);
        hash.AddValue(SnapshotRetentionLimit);
        hash.AddValue(SnapshotWindow);
        hash.AddValue(CacheNodeType);
        hash.AddValue(AuthToken);
        hash.AddValue(AuthTokenUpdateStrategy);
        hash.AddValue(UserGroupIdsToAdd);
        hash.AddValue(UserGroupIdsToRemove);
        hash.AddValue(RemoveUserGroups);
        hash.AddValue(LogDeliveryConfigurations);
        hash.AddValue(IpDiscovery);
        hash.AddValue(TransitEncryptionEnabled);
        hash.AddValue(TransitEncryptionMode);
        hash.AddValue(ClusterMode);
        hash.AddValue(Durability);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
