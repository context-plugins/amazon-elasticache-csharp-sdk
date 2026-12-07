using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record UserGroup
{
    /// <summary>
    /// The ID of the user group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupId")]
    public string? UserGroupId { get; init; }

    /// <summary>
    /// Indicates user group status. Can be "creating", "active", "modifying", "deleting".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The options are valkey or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The list of user IDs that belong to the user group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIds")]
    public IReadOnlyList<string>? UserIds { get; init; }

    /// <summary>
    /// The minimum engine version required, which is Redis OSS 6.0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumEngineVersion")]
    public string? MinimumEngineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingChanges")]
    public UserGroupPendingChanges? PendingChanges { get; init; }

    /// <summary>
    /// A list of replication groups that the user group can access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroups")]
    public IReadOnlyList<string>? ReplicationGroups { get; init; }

    /// <summary>
    /// Indicates which serverless caches the specified user group is associated with. Available for Valkey, Redis OSS and Serverless Memcached only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessCaches")]
    public IReadOnlyList<string>? ServerlessCaches { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ARN")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserGroupId.ValueEquals(other.UserGroupId)
            && Status.ValueEquals(other.Status)
            && Engine.ValueEquals(other.Engine)
            && UserIds.ValueEquals(other.UserIds)
            && MinimumEngineVersion.ValueEquals(other.MinimumEngineVersion)
            && PendingChanges.ValueEquals(other.PendingChanges)
            && ReplicationGroups.ValueEquals(other.ReplicationGroups)
            && ServerlessCaches.ValueEquals(other.ServerlessCaches)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserGroupId);
        hash.AddValue(Status);
        hash.AddValue(Engine);
        hash.AddValue(UserIds);
        hash.AddValue(MinimumEngineVersion);
        hash.AddValue(PendingChanges);
        hash.AddValue(ReplicationGroups);
        hash.AddValue(ServerlessCaches);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
