using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record CacheSubnetGroup
{
    /// <summary>
    /// The name of the cache subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSubnetGroupName")]
    public string? CacheSubnetGroupName { get; init; }

    /// <summary>
    /// The description of the cache subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSubnetGroupDescription")]
    public string? CacheSubnetGroupDescription { get; init; }

    /// <summary>
    /// The Amazon Virtual Private Cloud identifier (VPC ID) of the cache subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// A list of subnets associated with the cache subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subnets")]
    public IReadOnlyList<Subnet>? Subnets { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the cache subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ARN")]
    public string? Arn { get; init; }

    /// <summary>
    /// Either ipv4 | ipv6 | dual_stack. IPv6 is supported for workloads using Valkey 7.2 and above, Redis OSS engine version 6.2 to 7.1 or Memcached engine version 1.6.6 and above on all instances built on the Nitro system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedNetworkTypes")]
    public IReadOnlyList<SupportedNetworkType>? SupportedNetworkTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CacheSubnetGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CacheSubnetGroupName.ValueEquals(other.CacheSubnetGroupName)
            && CacheSubnetGroupDescription.ValueEquals(other.CacheSubnetGroupDescription)
            && VpcId.ValueEquals(other.VpcId)
            && Subnets.ValueEquals(other.Subnets)
            && Arn.ValueEquals(other.Arn)
            && SupportedNetworkTypes.ValueEquals(other.SupportedNetworkTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CacheSubnetGroupName);
        hash.AddValue(CacheSubnetGroupDescription);
        hash.AddValue(VpcId);
        hash.AddValue(Subnets);
        hash.AddValue(Arn);
        hash.AddValue(SupportedNetworkTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
