using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.AmazonElasticacheApi;

/// <summary>
/// The inputs of the CreateCacheCluster operation.
/// </summary>
public sealed record CreateCacheClusterRequest
{
    public required ActionCreateCacheClusterRequest Body { get; init; }
}
