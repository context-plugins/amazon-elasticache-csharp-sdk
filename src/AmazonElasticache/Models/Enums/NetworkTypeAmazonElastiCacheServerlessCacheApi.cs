using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The IP protocol version used by the serverless cache. Must be either ipv4 | ipv6 | dual_stack. ipv6 is only supported with IPv6-only subnets. If not specified, defaults to ipv4, unless all provided subnets are IPv6-only, in which case it defaults to ipv6.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NetworkTypeAmazonElastiCacheServerlessCacheApi>))]
public sealed class NetworkTypeAmazonElastiCacheServerlessCacheApi : OpenStringEnum<NetworkTypeAmazonElastiCacheServerlessCacheApi>
{
    private NetworkTypeAmazonElastiCacheServerlessCacheApi(string value) : base(value)
    {
    }

    public static readonly NetworkTypeAmazonElastiCacheServerlessCacheApi Ipv4 = new("ipv4");

    public static readonly NetworkTypeAmazonElastiCacheServerlessCacheApi Ipv6 = new("ipv6");

    public static readonly NetworkTypeAmazonElastiCacheServerlessCacheApi DualStack = new("dual_stack");

    public TResult Match<TResult>(Func<TResult> onIpv4,
        Func<TResult> onIpv6,
        Func<TResult> onDualStack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ when this == DualStack => onDualStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onIpv6, Action onDualStack, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else if (this == DualStack) onDualStack();
        else otherwise(Value);
    }
}
