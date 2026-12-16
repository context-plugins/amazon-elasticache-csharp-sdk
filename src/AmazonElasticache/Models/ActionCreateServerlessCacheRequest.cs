using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record ActionCreateServerlessCacheRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "CreateServerlessCache";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// User-provided identifier for the serverless cache. This parameter is stored as a lowercase string.
    /// </summary>
    [JsonPropertyName("ServerlessCacheName")]
    public required string ServerlessCacheName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// User-provided description for the serverless cache. The default is NULL, i.e. if no description is provided then an empty string will be returned. The maximum length is 255 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of the cache engine to be used for creating the serverless cache.
    /// </summary>
    [JsonPropertyName("Engine")]
    public required string Engine
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the cache engine that will be used to create the serverless cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MajorEngineVersion")]
    public string? MajorEngineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheUsageLimits")]
    public CacheUsageLimits? CacheUsageLimits { get; init; }

    /// <summary>
    /// ARN of the customer managed key for encrypting the data at rest. If no KMS key is provided, a default service key is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// A list of the one or more VPC security groups to be associated with the serverless cache. The security group will authorize traffic access for the VPC end-point (private-link). If no other information is given this will be the VPC’s Default Security Group that is associated with the cluster VPC end-point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The ARN(s) of the snapshot that the new serverless cache will be created from. Available for Valkey, Redis OSS and Serverless Memcached only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotArnsToRestore")]
    public IReadOnlyList<string>? SnapshotArnsToRestore { get; init; }

    /// <summary>
    /// The list of tags (key, value) pairs to be added to the serverless cache resource. Default is NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The identifier of the UserGroup to be associated with the serverless cache. Available for Valkey and Redis OSS only. Default is NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupId")]
    public string? UserGroupId { get; init; }

    /// <summary>
    /// A list of the identifiers of the subnets where the VPC endpoint for the serverless cache will be deployed. All the subnetIds must belong to the same VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The number of days for which ElastiCache retains automatic snapshots before deleting them. Available for Valkey, Redis OSS and Serverless Memcached only. The maximum value allowed is 35 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotRetentionLimit")]
    public int? SnapshotRetentionLimit { get; init; }

    /// <summary>
    /// The daily time that snapshots will be created from the new serverless cache. By default this number is populated with 0, i.e. no snapshots will be created on an automatic daily basis. Available for Valkey, Redis OSS and Serverless Memcached only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DailySnapshotTime")]
    public string? DailySnapshotTime { get; init; }

    /// <summary>
    /// The IP protocol version used by the serverless cache. Must be either ipv4 | ipv6 | dual_stack. ipv6 is only supported with IPv6-only subnets. If not specified, defaults to ipv4, unless all provided subnets are IPv6-only, in which case it defaults to ipv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeAmazonElastiCacheServerlessCacheApi? NetworkType { get; init; }

    /// <summary>
    /// The connection type for the serverless cache. Must be either vpc | public. Use vpc to access the cache through a VPC endpoint, or public to access the cache over the internet. If not specified, defaults to vpc. This value cannot be changed after the serverless cache is created. Setting this to public requires Valkey 9 or above.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionType")]
    public ConnectionTypeAmazonElastiCacheServerlessCacheApi? ConnectionType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateServerlessCacheRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ServerlessCacheName.ValueEquals(other.ServerlessCacheName)
            && Description.ValueEquals(other.Description)
            && Engine.ValueEquals(other.Engine)
            && MajorEngineVersion.ValueEquals(other.MajorEngineVersion)
            && CacheUsageLimits.ValueEquals(other.CacheUsageLimits)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SnapshotArnsToRestore.ValueEquals(other.SnapshotArnsToRestore)
            && Tags.ValueEquals(other.Tags)
            && UserGroupId.ValueEquals(other.UserGroupId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && SnapshotRetentionLimit.ValueEquals(other.SnapshotRetentionLimit)
            && DailySnapshotTime.ValueEquals(other.DailySnapshotTime)
            && NetworkType.ValueEquals(other.NetworkType)
            && ConnectionType.ValueEquals(other.ConnectionType)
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
        hash.AddValue(Engine);
        hash.AddValue(MajorEngineVersion);
        hash.AddValue(CacheUsageLimits);
        hash.AddValue(KmsKeyId);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SnapshotArnsToRestore);
        hash.AddValue(Tags);
        hash.AddValue(UserGroupId);
        hash.AddValue(SubnetIds);
        hash.AddValue(SnapshotRetentionLimit);
        hash.AddValue(DailySnapshotTime);
        hash.AddValue(NetworkType);
        hash.AddValue(ConnectionType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
