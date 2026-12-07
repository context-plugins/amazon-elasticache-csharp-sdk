using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the IncreaseNodeGroupsInGlobalReplicationGroup operation.
/// </summary>
public sealed record IncreaseNodeGroupsInGlobalReplicationGroupRequest
{
    public required ActionIncreaseNodeGroupsInGlobalReplicationGroupRequest Body { get; init; }
}
