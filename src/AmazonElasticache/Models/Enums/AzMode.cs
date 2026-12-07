using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies whether the nodes in this Memcached cluster are created in a single Availability Zone or created across multiple Availability Zones in the cluster's region. This parameter is only supported for Memcached clusters. If the AZMode and PreferredAvailabilityZones are not specified, ElastiCache assumes single-az mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AzMode>))]
public sealed class AzMode : OpenStringEnum<AzMode>
{
    private AzMode(string value) : base(value)
    {
    }

    public static readonly AzMode SingleAz = new("single-az");

    public static readonly AzMode CrossAz = new("cross-az");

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
