using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheSubnetGroupApi;

/// <summary>
/// The inputs of the DeleteCacheSubnetGroup operation.
/// </summary>
public sealed record DeleteCacheSubnetGroupRequest
{
    public required ActionDeleteCacheSubnetGroupRequest Body { get; init; }
}
