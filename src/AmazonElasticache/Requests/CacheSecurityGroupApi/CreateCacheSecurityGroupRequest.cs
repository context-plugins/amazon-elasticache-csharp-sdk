using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.CacheSecurityGroupApi;

/// <summary>
/// The inputs of the CreateCacheSecurityGroup operation.
/// </summary>
public sealed record CreateCacheSecurityGroupRequest
{
    public required ActionCreateCacheSecurityGroupRequest Body { get; init; }
}
