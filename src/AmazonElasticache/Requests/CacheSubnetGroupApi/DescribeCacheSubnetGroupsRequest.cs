using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheSubnetGroupApi;

/// <summary>
/// The inputs of the DescribeCacheSubnetGroups operation.
/// </summary>
public sealed record DescribeCacheSubnetGroupsRequest
{
    public required ActionDescribeCacheSubnetGroupsRequest Body { get; init; }
}
