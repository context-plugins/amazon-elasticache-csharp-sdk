using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the RevokeCacheSecurityGroupIngress operation.
/// </summary>
public sealed record RevokeCacheSecurityGroupIngressRequest
{
    public required ActionRevokeCacheSecurityGroupIngressRequest Body { get; init; }
}
