using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.AmazonElasticacheApi;

/// <summary>
/// The inputs of the DeleteCacheCluster operation.
/// </summary>
public sealed record DeleteCacheClusterRequest
{
    public required ActionDeleteCacheClusterRequest Body { get; init; }
}
