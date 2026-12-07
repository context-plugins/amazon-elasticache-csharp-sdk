using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the DescribeReservedCacheNodes operation.
/// </summary>
public sealed record DescribeReservedCacheNodesRequest
{
    public required ActionDescribeReservedCacheNodesRequest Body { get; init; }
}
