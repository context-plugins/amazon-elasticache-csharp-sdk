using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies whether the new nodes in this Memcached cluster are all created in a single Availability Zone or created across multiple Availability Zones. Valid values: single-az | cross-az. This option is only supported for Memcached clusters. You cannot specify single-az if the Memcached cluster already has cache nodes in different Availability Zones. If cross-az is specified, existing Memcached nodes remain in their current Availability Zone. Only newly created nodes are located in different Availability Zones.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AzModeAmazonElastiCacheOperationsApi>))]
public sealed class AzModeAmazonElastiCacheOperationsApi : OpenStringEnum<AzModeAmazonElastiCacheOperationsApi>
{
    private AzModeAmazonElastiCacheOperationsApi(string value) : base(value)
    {
    }

    public static readonly AzModeAmazonElastiCacheOperationsApi SingleAz = new("single-az");

    public static readonly AzModeAmazonElastiCacheOperationsApi CrossAz = new("cross-az");

    public TResult Match<TResult>(Func<TResult> onSingleAz, Func<TResult> onCrossAz, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleAz => onSingleAz(),
            _ when this == CrossAz => onCrossAz(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleAz, Action onCrossAz, Action<string> otherwise)
    {
        if (this == SingleAz) onSingleAz();
        else if (this == CrossAz) onCrossAz();
        else otherwise(Value);
    }
}
