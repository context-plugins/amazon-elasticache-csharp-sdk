using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheParameterGroupApi;

/// <summary>
/// The inputs of the CreateCacheParameterGroup operation.
/// </summary>
public sealed record CreateCacheParameterGroupRequest
{
    public required ActionCreateCacheParameterGroupRequest Body { get; init; }
}
