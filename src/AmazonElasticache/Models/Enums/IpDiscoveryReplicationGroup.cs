using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The network type you choose when modifying a cluster, either ipv4 | ipv6. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 or Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpDiscoveryReplicationGroup>))]
public sealed class IpDiscoveryReplicationGroup : OpenStringEnum<IpDiscoveryReplicationGroup>
{
    private IpDiscoveryReplicationGroup(string value) : base(value)
    {
    }

    public static readonly IpDiscoveryReplicationGroup Ipv4 = new("ipv4");

    public static readonly IpDiscoveryReplicationGroup Ipv6 = new("ipv6");

    public TResult Match<TResult>(Func<TResult> onIpv4, Func<TResult> onIpv6, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onIpv6, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else otherwise(Value);
    }
}
