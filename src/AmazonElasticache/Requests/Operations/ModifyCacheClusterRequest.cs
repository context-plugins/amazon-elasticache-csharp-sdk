using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the ModifyCacheCluster operation.
/// </summary>
public sealed record ModifyCacheClusterRequest
{
    public required ActionModifyCacheClusterRequest Body { get; init; }
}
