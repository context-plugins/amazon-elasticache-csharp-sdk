using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheParameterGroupApi;

/// <summary>
/// The inputs of the ResetCacheParameterGroup operation.
/// </summary>
public sealed record ResetCacheParameterGroupRequest
{
    public required ActionResetCacheParameterGroupRequest Body { get; init; }
}
