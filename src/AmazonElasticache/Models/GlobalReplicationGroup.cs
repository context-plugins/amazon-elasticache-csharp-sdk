using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record GlobalReplicationGroup
{
    /// <summary>
    /// The name of the Global datastore
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalReplicationGroupId")]
    public string? GlobalReplicationGroupId { get; init; }

    /// <summary>
    /// The optional description of the Global datastore
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalReplicationGroupDescription")]
    public string? GlobalReplicationGroupDescription { get; init; }

    /// <summary>
    /// The status of the Global datastore
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The cache node type of the Global datastore
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// The ElastiCache engine. For Valkey or Redis OSS only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The ElastiCache engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The replication groups that comprise the Global datastore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Members")]
    public IReadOnlyList<GlobalReplicationGroupMember>? Members { get; init; }

    /// <summary>
    /// A flag that indicates whether the Global datastore is cluster enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClusterEnabled")]
    public bool? ClusterEnabled { get; init; }

    /// <summary>
    /// Indicates the slot configuration and global identifier for each slice group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalNodeGroups")]
    public IReadOnlyList<GlobalNodeGroup>? GlobalNodeGroups { get; init; }

    /// <summary>
    /// A flag that enables using an AuthToken (password) when issuing Valkey or Redis OSS commands. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthTokenEnabled")]
    public bool? AuthTokenEnabled { get; init; }

    /// <summary>
    /// A flag that enables in-transit encryption when set to true. Required: Only available when creating a replication group in an Amazon VPC using Redis OSS version 3.2.6, 4.x or later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionEnabled")]
    public bool? TransitEncryptionEnabled { get; init; }

    /// <summary>
    /// A flag that enables encryption at rest when set to true. You cannot modify the value of AtRestEncryptionEnabled after the replication group is created. To enable encryption at rest on a replication group you must set AtRestEncryptionEnabled to true when you create the replication group. Required: Only available when creating a replication group in an Amazon VPC using Redis OSS version 3.2.6, 4.x or later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AtRestEncryptionEnabled")]
    public bool? AtRestEncryptionEnabled { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the global replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ARN")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GlobalReplicationGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GlobalReplicationGroupId.ValueEquals(other.GlobalReplicationGroupId)
            && GlobalReplicationGroupDescription.ValueEquals(other.GlobalReplicationGroupDescription)
            && Status.ValueEquals(other.Status)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && Engine.ValueEquals(other.Engine)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && Members.ValueEquals(other.Members)
            && ClusterEnabled.ValueEquals(other.ClusterEnabled)
            && GlobalNodeGroups.ValueEquals(other.GlobalNodeGroups)
            && AuthTokenEnabled.ValueEquals(other.AuthTokenEnabled)
            && TransitEncryptionEnabled.ValueEquals(other.TransitEncryptionEnabled)
            && AtRestEncryptionEnabled.ValueEquals(other.AtRestEncryptionEnabled)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GlobalReplicationGroupId);
        hash.AddValue(GlobalReplicationGroupDescription);
        hash.AddValue(Status);
        hash.AddValue(CacheNodeType);
        hash.AddValue(Engine);
        hash.AddValue(EngineVersion);
        hash.AddValue(Members);
        hash.AddValue(ClusterEnabled);
        hash.AddValue(GlobalNodeGroups);
        hash.AddValue(AuthTokenEnabled);
        hash.AddValue(TransitEncryptionEnabled);
        hash.AddValue(AtRestEncryptionEnabled);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
