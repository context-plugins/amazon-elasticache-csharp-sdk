using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record ServerlessCacheAmazonElastiCacheServerlessCacheApi
{
    /// <summary>
    /// The unique identifier of the serverless cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessCacheName")]
    public string? ServerlessCacheName { get; init; }

    /// <summary>
    /// A description of the serverless cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// When the serverless cache was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The current status of the serverless cache. The allowed values are CREATING, AVAILABLE, DELETING, CREATE-FAILED and MODIFYING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The engine the serverless cache is compatible with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The version number of the engine the serverless cache is compatible with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MajorEngineVersion")]
    public string? MajorEngineVersion { get; init; }

    /// <summary>
    /// The name and version number of the engine the serverless cache is compatible with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullEngineVersion")]
    public string? FullEngineVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheUsageLimits")]
    public CacheUsageLimits? CacheUsageLimits { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services Key Management Service (KMS) key that is used to encrypt data at rest in the serverless cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// Indicates the type of encryption for data stored at rest in the serverless cache. Serverless caches are always encrypted at rest. The value is sse-elasticache if an ElastiCache service-managed key is used, or sse-kms if a customer-managed KMS key is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageEncryptionType")]
    public StorageEncryptionTypeServerlessCache? StorageEncryptionType { get; init; }

    /// <summary>
    /// The IDs of the EC2 security groups associated with the serverless cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public Endpoint? Endpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReaderEndpoint")]
    public Endpoint? ReaderEndpoint { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the serverless cache.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ARN")]
    public string? Arn { get; init; }

    /// <summary>
    /// The identifier of the user group associated with the serverless cache. Available for Valkey and Redis OSS only. Default is NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupId")]
    public string? UserGroupId { get; init; }

    /// <summary>
    /// If no subnet IDs are given and your VPC is in us-west-1, then ElastiCache will select 2 default subnets across AZs in your VPC. For all other Regions, if no subnet IDs are given then ElastiCache will select 3 default subnets across AZs in your default VPC.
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
    /// The daily time that a cache snapshot will be created. Default is NULL, i.e. snapshots will not be created at a specific time on a daily basis. Available for Valkey, Redis OSS and Serverless Memcached only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DailySnapshotTime")]
    public string? DailySnapshotTime { get; init; }

    /// <summary>
    /// The type of IP address protocol used by the serverless cache. Must be either ipv4 | ipv6 | dual_stack. ipv6 is only supported with IPv6-only subnets. If not specified, defaults to ipv4, unless all provided subnets are IPv6-only, in which case it defaults to ipv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeServerlessCache? NetworkType { get; init; }

    /// <summary>
    /// The connection type for the serverless cache. Must be either vpc | public. If not specified, defaults to vpc.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionType")]
    public ConnectionTypeServerlessCache? ConnectionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Migration")]
    public MigrationSummary? Migration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServerlessCacheAmazonElastiCacheServerlessCacheApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServerlessCacheName.ValueEquals(other.ServerlessCacheName)
            && Description.ValueEquals(other.Description)
            && CreateTime.ValueEquals(other.CreateTime)
            && Status.ValueEquals(other.Status)
            && Engine.ValueEquals(other.Engine)
            && MajorEngineVersion.ValueEquals(other.MajorEngineVersion)
            && FullEngineVersion.ValueEquals(other.FullEngineVersion)
            && CacheUsageLimits.ValueEquals(other.CacheUsageLimits)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && StorageEncryptionType.ValueEquals(other.StorageEncryptionType)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && Endpoint.ValueEquals(other.Endpoint)
            && ReaderEndpoint.ValueEquals(other.ReaderEndpoint)
            && Arn.ValueEquals(other.Arn)
            && UserGroupId.ValueEquals(other.UserGroupId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && SnapshotRetentionLimit.ValueEquals(other.SnapshotRetentionLimit)
            && DailySnapshotTime.ValueEquals(other.DailySnapshotTime)
            && NetworkType.ValueEquals(other.NetworkType)
            && ConnectionType.ValueEquals(other.ConnectionType)
            && Migration.ValueEquals(other.Migration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServerlessCacheName);
        hash.AddValue(Description);
        hash.AddValue(CreateTime);
        hash.AddValue(Status);
        hash.AddValue(Engine);
        hash.AddValue(MajorEngineVersion);
        hash.AddValue(FullEngineVersion);
        hash.AddValue(CacheUsageLimits);
        hash.AddValue(KmsKeyId);
        hash.AddValue(StorageEncryptionType);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(Endpoint);
        hash.AddValue(ReaderEndpoint);
        hash.AddValue(Arn);
        hash.AddValue(UserGroupId);
        hash.AddValue(SubnetIds);
        hash.AddValue(SnapshotRetentionLimit);
        hash.AddValue(DailySnapshotTime);
        hash.AddValue(NetworkType);
        hash.AddValue(ConnectionType);
        hash.AddValue(Migration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
