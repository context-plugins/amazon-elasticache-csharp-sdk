using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The connection type for the serverless cache. Must be either vpc | public. Use vpc to access the cache through a VPC endpoint, or public to access the cache over the internet. If not specified, defaults to vpc. This value cannot be changed after the serverless cache is created. Setting this to public requires Valkey 9 or above.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionTypeAmazonElastiCacheServerlessCacheApi>))]
public sealed class ConnectionTypeAmazonElastiCacheServerlessCacheApi : OpenStringEnum<ConnectionTypeAmazonElastiCacheServerlessCacheApi>
{
    private ConnectionTypeAmazonElastiCacheServerlessCacheApi(string value) : base(value)
    {
    }

    public static readonly ConnectionTypeAmazonElastiCacheServerlessCacheApi Vpc = new("vpc");

    public static readonly ConnectionTypeAmazonElastiCacheServerlessCacheApi Public = new("public");

    public TResult Match<TResult>(Func<TResult> onVpc, Func<TResult> onPublic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ when this == Public => onPublic(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc, Action onPublic, Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else if (this == Public) onPublic();
        else otherwise(Value);
    }
}
