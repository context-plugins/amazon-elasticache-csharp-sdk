using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The event source to retrieve events for. If no value is specified, all events are returned.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType CacheCluster = new("cache-cluster");

    public static readonly SourceType CacheParameterGroup = new("cache-parameter-group");

    public static readonly SourceType CacheSecurityGroup = new("cache-security-group");

    public static readonly SourceType CacheSubnetGroup = new("cache-subnet-group");

    public static readonly SourceType ReplicationGroup = new("replication-group");

    public static readonly SourceType ServerlessCache = new("serverless-cache");

    public static readonly SourceType ServerlessCacheSnapshot = new("serverless-cache-snapshot");

    public static readonly SourceType User = new("user");

    public static readonly SourceType UserGroup = new("user-group");

    public TResult Match<TResult>(Func<TResult> onCacheCluster,
        Func<TResult> onCacheParameterGroup,
        Func<TResult> onCacheSecurityGroup,
        Func<TResult> onCacheSubnetGroup,
        Func<TResult> onReplicationGroup,
        Func<TResult> onServerlessCache,
        Func<TResult> onServerlessCacheSnapshot,
        Func<TResult> onUser,
        Func<TResult> onUserGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CacheCluster => onCacheCluster(),
            _ when this == CacheParameterGroup => onCacheParameterGroup(),
            _ when this == CacheSecurityGroup => onCacheSecurityGroup(),
            _ when this == CacheSubnetGroup => onCacheSubnetGroup(),
            _ when this == ReplicationGroup => onReplicationGroup(),
            _ when this == ServerlessCache => onServerlessCache(),
            _ when this == ServerlessCacheSnapshot => onServerlessCacheSnapshot(),
            _ when this == User => onUser(),
            _ when this == UserGroup => onUserGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onCacheCluster,
        Action onCacheParameterGroup,
        Action onCacheSecurityGroup,
        Action onCacheSubnetGroup,
        Action onReplicationGroup,
        Action onServerlessCache,
        Action onServerlessCacheSnapshot,
        Action onUser,
        Action onUserGroup,
        Action<string> otherwise)
    {
        if (this == CacheCluster) onCacheCluster();
        else if (this == CacheParameterGroup) onCacheParameterGroup();
        else if (this == CacheSecurityGroup) onCacheSecurityGroup();
        else if (this == CacheSubnetGroup) onCacheSubnetGroup();
        else if (this == ReplicationGroup) onReplicationGroup();
        else if (this == ServerlessCache) onServerlessCache();
        else if (this == ServerlessCacheSnapshot) onServerlessCacheSnapshot();
        else if (this == User) onUser();
        else if (this == UserGroup) onUserGroup();
        else otherwise(Value);
    }
}
