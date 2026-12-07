using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the RebalanceSlotsInGlobalReplicationGroup operation.
/// </summary>
public sealed record RebalanceSlotsInGlobalReplicationGroupRequest
{
    public required ActionRebalanceSlotsInGlobalReplicationGroupRequest Body { get; init; }
}
