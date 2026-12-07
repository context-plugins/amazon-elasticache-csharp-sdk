using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheSubnetGroupApi;

/// <summary>
/// The inputs of the ModifyCacheSubnetGroup operation.
/// </summary>
public sealed record ModifyCacheSubnetGroupRequest
{
    public required ActionModifyCacheSubnetGroupRequest Body { get; init; }
}
