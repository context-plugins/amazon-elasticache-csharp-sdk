using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ReservedCacheNodesOffering
{
    /// <summary>
    /// A unique identifier for the reserved cache node offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedCacheNodesOfferingId")]
    public string? ReservedCacheNodesOfferingId { get; init; }

    /// <summary>
    /// The cache node type for the reserved cache node. The following node types are supported by ElastiCache. Generally speaking, the current generation types provide more memory and computational power at lower cost when compared to their equivalent previous generation counterparts. General purpose: Current generation: M7g node types: cache.m7g.large, cache.m7g.xlarge, cache.m7g.2xlarge, cache.m7g.4xlarge, cache.m7g.8xlarge, cache.m7g.12xlarge, cache.m7g.16xlarge For region availability, see Supported Node Types M6g node types (available only for Redis OSS engine version 5.0.6 onward and for Memcac
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// The duration of the offering. in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The fixed price charged for this offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FixedPrice")]
    public double? FixedPrice { get; init; }

    /// <summary>
    /// The hourly price charged for this offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsagePrice")]
    public double? UsagePrice { get; init; }

    /// <summary>
    /// The cache engine used by the offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductDescription")]
    public string? ProductDescription { get; init; }

    /// <summary>
    /// The offering type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingType")]
    public string? OfferingType { get; init; }

    /// <summary>
    /// The recurring price charged to run this reserved cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCharges")]
    public IReadOnlyList<RecurringCharge>? RecurringCharges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedCacheNodesOffering? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservedCacheNodesOfferingId.ValueEquals(other.ReservedCacheNodesOfferingId)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && Duration.ValueEquals(other.Duration)
            && FixedPrice.ValueEquals(other.FixedPrice)
            && UsagePrice.ValueEquals(other.UsagePrice)
            && ProductDescription.ValueEquals(other.ProductDescription)
            && OfferingType.ValueEquals(other.OfferingType)
            && RecurringCharges.ValueEquals(other.RecurringCharges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReservedCacheNodesOfferingId);
        hash.AddValue(CacheNodeType);
        hash.AddValue(Duration);
        hash.AddValue(FixedPrice);
        hash.AddValue(UsagePrice);
        hash.AddValue(ProductDescription);
        hash.AddValue(OfferingType);
        hash.AddValue(RecurringCharges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
