using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies the origin of this event - a cluster, a parameter group, a security group, etc.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTypeEvent>))]
public sealed class SourceTypeEvent : OpenStringEnum<SourceTypeEvent>
{
    private SourceTypeEvent(string value) : base(value)
    {
    }

    public static readonly SourceTypeEvent CacheCluster = new("cache-cluster");

    public static readonly SourceTypeEvent CacheParameterGroup = new("cache-parameter-group");

    public static readonly SourceTypeEvent CacheSecurityGroup = new("cache-security-group");

    public static readonly SourceTypeEvent CacheSubnetGroup = new("cache-subnet-group");

    public static readonly SourceTypeEvent ReplicationGroup = new("replication-group");

    public static readonly SourceTypeEvent ServerlessCache = new("serverless-cache");

    public static readonly SourceTypeEvent ServerlessCacheSnapshot = new("serverless-cache-snapshot");

    public static readonly SourceTypeEvent User = new("user");

    public static readonly SourceTypeEvent UserGroup = new("user-group");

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
