using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the DecreaseNodeGroupsInGlobalReplicationGroup operation.
/// </summary>
public sealed record DecreaseNodeGroupsInGlobalReplicationGroupRequest
{
    public required ActionDecreaseNodeGroupsInGlobalReplicationGroupRequest Body { get; init; }
}
