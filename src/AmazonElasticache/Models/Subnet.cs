using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record Subnet
{
    /// <summary>
    /// The unique identifier for the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIdentifier")]
    public string? SubnetIdentifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZone")]
    public AvailabilityZone? SubnetAvailabilityZone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetOutpost")]
    public SubnetOutpost? SubnetOutpost { get; init; }

    /// <summary>
    /// Either ipv4 | ipv6 | dual_stack. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 or Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedNetworkTypes")]
    public IReadOnlyList<SupportedNetworkType>? SupportedNetworkTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Subnet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetIdentifier.ValueEquals(other.SubnetIdentifier)
            && SubnetAvailabilityZone.ValueEquals(other.SubnetAvailabilityZone)
            && SubnetOutpost.ValueEquals(other.SubnetOutpost)
            && SupportedNetworkTypes.ValueEquals(other.SupportedNetworkTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetIdentifier);
        hash.AddValue(SubnetAvailabilityZone);
        hash.AddValue(SubnetOutpost);
        hash.AddValue(SupportedNetworkTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
