using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the DescribeReservedCacheNodesOfferings operation.
/// </summary>
public sealed record DescribeReservedCacheNodesOfferingsRequest
{
    public required ActionDescribeReservedCacheNodesOfferingsRequest Body { get; init; }
}
