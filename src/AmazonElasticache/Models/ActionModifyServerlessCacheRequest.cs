using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionModifyServerlessCacheRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "ModifyServerlessCache";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// User-provided identifier for the serverless cache to be modified.
    /// </summary>
    [JsonPropertyName("ServerlessCacheName")]
    public required string ServerlessCacheName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// User provided description for the serverless cache. Default = NULL, i.e. the existing description is not removed/modified. The description has a maximum length of 255 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheUsageLimits")]
    public CacheUsageLimits? CacheUsageLimits { get; init; }

    /// <summary>
    /// The identifier of the UserGroup to be removed from association with the Valkey and Redis OSS serverless cache. Available for Valkey and Redis OSS only. Default is NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoveUserGroup")]
    public bool? RemoveUserGroup { get; init; }

    /// <summary>
    /// The identifier of the UserGroup to be associated with the serverless cache. Available for Valkey and Redis OSS only. Default is NULL - the existing UserGroup is not removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupId")]
    public string? UserGroupId { get; init; }

    /// <summary>
    /// The new list of VPC security groups to be associated with the serverless cache. Populating this list means the current VPC security groups will be removed. This security group is used to authorize traffic access for the VPC end-point (private-link). Default = NULL - the existing list of VPC security groups is not removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The number of days for which Elasticache retains automatic snapshots before deleting them. Available for Valkey, Redis OSS and Serverless Memcached only. Default = NULL, i.e. the existing snapshot-retention-limit will not be removed or modified. The maximum value allowed is 35 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotRetentionLimit")]
    public int? SnapshotRetentionLimit { get; init; }

    /// <summary>
    /// The daily time during which Elasticache begins taking a daily snapshot of the serverless cache. Available for Valkey, Redis OSS and Serverless Memcached only. The default is NULL, i.e. the existing snapshot time configured for the cluster is not removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DailySnapshotTime")]
    public string? DailySnapshotTime { get; init; }

    /// <summary>
    /// Modifies the engine listed in a serverless cache request. The options are valkey, memcached or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// Modifies the engine vesion listed in a serverless cache request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MajorEngineVersion")]
    public string? MajorEngineVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyServerlessCacheRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ServerlessCacheName.ValueEquals(other.ServerlessCacheName)
            && Description.ValueEquals(other.Description)
            && CacheUsageLimits.ValueEquals(other.CacheUsageLimits)
            && RemoveUserGroup.ValueEquals(other.RemoveUserGroup)
            && UserGroupId.ValueEquals(other.UserGroupId)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SnapshotRetentionLimit.ValueEquals(other.SnapshotRetentionLimit)
            && DailySnapshotTime.ValueEquals(other.DailySnapshotTime)
            && Engine.ValueEquals(other.Engine)
            && MajorEngineVersion.ValueEquals(other.MajorEngineVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ServerlessCacheName);
        hash.AddValue(Description);
        hash.AddValue(CacheUsageLimits);
        hash.AddValue(RemoveUserGroup);
        hash.AddValue(UserGroupId);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SnapshotRetentionLimit);
        hash.AddValue(DailySnapshotTime);
        hash.AddValue(Engine);
        hash.AddValue(MajorEngineVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
