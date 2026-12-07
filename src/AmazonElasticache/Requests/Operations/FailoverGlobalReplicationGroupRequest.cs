using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the FailoverGlobalReplicationGroup operation.
/// </summary>
public sealed record FailoverGlobalReplicationGroupRequest
{
    public required ActionFailoverGlobalReplicationGroupRequest Body { get; init; }
}
