using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ReservedCacheNode
{
    /// <summary>
    /// The unique identifier for the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedCacheNodeId")]
    public string? ReservedCacheNodeId { get; init; }

    /// <summary>
    /// The offering identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedCacheNodesOfferingId")]
    public string? ReservedCacheNodesOfferingId { get; init; }

    /// <summary>
    /// The cache node type for the reserved cache nodes. The following node types are supported by ElastiCache. Generally speaking, the current generation types provide more memory and computational power at lower cost when compared to their equivalent previous generation counterparts. General purpose: Current generation: M7g node types: cache.m7g.large, cache.m7g.xlarge, cache.m7g.2xlarge, cache.m7g.4xlarge, cache.m7g.8xlarge, cache.m7g.12xlarge, cache.m7g.16xlarge For region availability, see Supported Node Types M6g node types (available only for Redis OSS engine version 5.0.6 onward and for Memca
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// The time the reservation started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The duration of the reservation in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The fixed price charged for this reserved cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FixedPrice")]
    public double? FixedPrice { get; init; }

    /// <summary>
    /// The hourly price charged for this reserved cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsagePrice")]
    public double? UsagePrice { get; init; }

    /// <summary>
    /// The number of cache nodes that have been reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeCount")]
    public int? CacheNodeCount { get; init; }

    /// <summary>
    /// The description of the reserved cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductDescription")]
    public string? ProductDescription { get; init; }

    /// <summary>
    /// The offering type of this reserved cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingType")]
    public string? OfferingType { get; init; }

    /// <summary>
    /// The state of the reserved cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The recurring price charged to run this reserved cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCharges")]
    public IReadOnlyList<RecurringCharge>? RecurringCharges { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the reserved cache node. Example: arn:aws:elasticache:us-east-1:123456789012:reserved-instance:ri-2017-03-27-08-33-25-582
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationARN")]
    public string? ReservationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedCacheNode? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReservedCacheNodeId.ValueEquals(other.ReservedCacheNodeId)
            && ReservedCacheNodesOfferingId.ValueEquals(other.ReservedCacheNodesOfferingId)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && StartTime.ValueEquals(other.StartTime)
            && Duration.ValueEquals(other.Duration)
            && FixedPrice.ValueEquals(other.FixedPrice)
            && UsagePrice.ValueEquals(other.UsagePrice)
            && CacheNodeCount.ValueEquals(other.CacheNodeCount)
            && ProductDescription.ValueEquals(other.ProductDescription)
            && OfferingType.ValueEquals(other.OfferingType)
            && State.ValueEquals(other.State)
            && RecurringCharges.ValueEquals(other.RecurringCharges)
            && ReservationArn.ValueEquals(other.ReservationArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReservedCacheNodeId);
        hash.AddValue(ReservedCacheNodesOfferingId);
        hash.AddValue(CacheNodeType);
        hash.AddValue(StartTime);
        hash.AddValue(Duration);
        hash.AddValue(FixedPrice);
        hash.AddValue(UsagePrice);
        hash.AddValue(CacheNodeCount);
        hash.AddValue(ProductDescription);
        hash.AddValue(OfferingType);
        hash.AddValue(State);
        hash.AddValue(RecurringCharges);
        hash.AddValue(ReservationArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
