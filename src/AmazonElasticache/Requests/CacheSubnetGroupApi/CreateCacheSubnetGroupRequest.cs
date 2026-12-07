using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheSubnetGroupApi;

/// <summary>
/// The inputs of the CreateCacheSubnetGroup operation.
/// </summary>
public sealed record CreateCacheSubnetGroupRequest
{
    public required ActionCreateCacheSubnetGroupRequest Body { get; init; }
}
