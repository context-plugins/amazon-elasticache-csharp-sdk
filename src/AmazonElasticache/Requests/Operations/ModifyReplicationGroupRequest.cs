using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the ModifyReplicationGroup operation.
/// </summary>
public sealed record ModifyReplicationGroupRequest
{
    public required ActionModifyReplicationGroupRequest Body { get; init; }
}
