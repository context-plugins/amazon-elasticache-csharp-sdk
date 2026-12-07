using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheParameterGroupApi;

/// <summary>
/// The inputs of the DeleteCacheParameterGroup operation.
/// </summary>
public sealed record DeleteCacheParameterGroupRequest
{
    public required ActionDeleteCacheParameterGroupRequest Body { get; init; }
}
