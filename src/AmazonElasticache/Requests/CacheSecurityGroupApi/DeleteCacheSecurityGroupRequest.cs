using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheSecurityGroupApi;

/// <summary>
/// The inputs of the DeleteCacheSecurityGroup operation.
/// </summary>
public sealed record DeleteCacheSecurityGroupRequest
{
    public required ActionDeleteCacheSecurityGroupRequest Body { get; init; }
}
