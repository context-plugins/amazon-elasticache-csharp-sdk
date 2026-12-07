using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the AuthorizeCacheSecurityGroupIngress operation.
/// </summary>
public sealed record AuthorizeCacheSecurityGroupIngressRequest
{
    public required ActionAuthorizeCacheSecurityGroupIngressRequest Body { get; init; }
}
