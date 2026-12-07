using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheParameterGroupApi;

/// <summary>
/// The inputs of the DescribeCacheParameterGroups operation.
/// </summary>
public sealed record DescribeCacheParameterGroupsRequest
{
    public required ActionDescribeCacheParameterGroupsRequest Body { get; init; }
}
