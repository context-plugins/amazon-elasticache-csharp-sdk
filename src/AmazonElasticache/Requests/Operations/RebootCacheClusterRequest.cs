using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the RebootCacheCluster operation.
/// </summary>
public sealed record RebootCacheClusterRequest
{
    public required ActionRebootCacheClusterRequest Body { get; init; }
}
