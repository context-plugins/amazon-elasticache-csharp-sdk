using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record ReplicationGroupPendingModifiedValues
{
    /// <summary>
    /// The primary cluster ID that is applied immediately (if --apply-immediately was specified), or during the next maintenance window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryClusterId")]
    public string? PrimaryClusterId { get; init; }

    /// <summary>
    /// Indicates the status of automatic failover for this Valkey or Redis OSS replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFailoverStatus")]
    public AutomaticFailoverStatus? AutomaticFailoverStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resharding")]
    public ReshardingStatus? Resharding { get; init; }

    /// <summary>
    /// The auth token status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthTokenStatus")]
    public AuthTokenStatus? AuthTokenStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroups")]
    public UserGroupsUpdateStatus? UserGroups { get; init; }

    /// <summary>
    /// The log delivery configurations being modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDeliveryConfigurations")]
    public IReadOnlyList<PendingLogDeliveryConfiguration>? LogDeliveryConfigurations { get; init; }

    /// <summary>
    /// A flag that enables in-transit encryption when set to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionEnabled")]
    public bool? TransitEncryptionEnabled { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationGroupPendingModifiedValues? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimaryClusterId.ValueEquals(other.PrimaryClusterId)
            && AutomaticFailoverStatus.ValueEquals(other.AutomaticFailoverStatus)
            && Resharding.ValueEquals(other.Resharding)
            && AuthTokenStatus.ValueEquals(other.AuthTokenStatus)
            && UserGroups.ValueEquals(other.UserGroups)
            && LogDeliveryConfigurations.ValueEquals(other.LogDeliveryConfigurations)
            && TransitEncryptionEnabled.ValueEquals(other.TransitEncryptionEnabled)
            && TransitEncryptionMode.ValueEquals(other.TransitEncryptionMode)
            && ClusterMode.ValueEquals(other.ClusterMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimaryClusterId);
        hash.AddValue(AutomaticFailoverStatus);
        hash.AddValue(Resharding);
        hash.AddValue(AuthTokenStatus);
        hash.AddValue(UserGroups);
        hash.AddValue(LogDeliveryConfigurations);
        hash.AddValue(TransitEncryptionEnabled);
        hash.AddValue(TransitEncryptionMode);
        hash.AddValue(ClusterMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
