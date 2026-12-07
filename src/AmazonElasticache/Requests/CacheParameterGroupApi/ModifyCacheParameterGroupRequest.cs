using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheParameterGroupApi;

/// <summary>
/// The inputs of the ModifyCacheParameterGroup operation.
/// </summary>
public sealed record ModifyCacheParameterGroupRequest
{
    public required ActionModifyCacheParameterGroupRequest Body { get; init; }
}
