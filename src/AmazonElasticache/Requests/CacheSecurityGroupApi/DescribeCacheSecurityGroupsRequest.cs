using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheSecurityGroupApi;

/// <summary>
/// The inputs of the DescribeCacheSecurityGroups operation.
/// </summary>
public sealed record DescribeCacheSecurityGroupsRequest
{
    public required ActionDescribeCacheSecurityGroupsRequest Body { get; init; }
}
